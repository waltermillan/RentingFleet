using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.ValueObjects;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Documents;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Mappers;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.Repositories
{
    /// <summary>
    /// MongoDB implementation of the rental repository.
    /// </summary>
    public class MongoRentalRepository(MongoService mongoService) : IRentalRepository
    {
        private readonly IMongoCollection<RentalDocument> _collection =
            mongoService.MongoDatabase.GetCollection<RentalDocument>("Rentals");

        /// <inheritdoc />
        public Task Add(Rental rental)
        {
            return _collection.InsertOneAsync(PersistenceMapper.ToDocument(rental));
        }

        /// <inheritdoc />
        public Task Update(Rental rental)
        {
            ArgumentNullException.ThrowIfNull(rental);

            var filter = Builders<RentalDocument>.Filter.Eq(existing => existing.Id, rental.Id.Value);
            return _collection.ReplaceOneAsync(filter, PersistenceMapper.ToDocument(rental));
        }

        /// <inheritdoc />
        public async Task<IEnumerable<Rental>> GetActive()
        {
            var documents = await _collection.Find(rental => rental.ReturnDate == null).ToListAsync();
            return documents.ConvertAll(PersistenceMapper.ToDomain);
        }

        /// <inheritdoc />
        public async Task<Rental> GetActiveByVehicleId(VehicleId vehicleId)
        {
            ArgumentNullException.ThrowIfNull(vehicleId);

            var document = await _collection
                .Find(rental => rental.VehicleId == vehicleId.Value && rental.ReturnDate == null)
                .FirstOrDefaultAsync();

            return document is null ? null : PersistenceMapper.ToDomain(document);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<Rental>> GetActiveByVehicleOrCustomer(VehicleId vehicleId, CustomerId customerId)
        {
            ArgumentNullException.ThrowIfNull(vehicleId);
            ArgumentNullException.ThrowIfNull(customerId);

            var documents = await _collection
                .Find(rental => rental.ReturnDate == null
                    && (rental.VehicleId == vehicleId.Value || rental.CustomerId == customerId.Value))
                .ToListAsync();

            return documents.ConvertAll(PersistenceMapper.ToDomain);
        }
    }
}
