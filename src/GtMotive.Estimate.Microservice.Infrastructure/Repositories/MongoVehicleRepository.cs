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
    /// MongoDB implementation of the vehicle repository.
    /// </summary>
    public class MongoVehicleRepository(MongoService mongoService) : IVehicleRepository
    {
        private readonly IMongoCollection<VehicleDocument> _collection =
            mongoService.MongoDatabase.GetCollection<VehicleDocument>("Vehicles");

        /// <inheritdoc />
        public Task Add(Vehicle vehicle)
        {
            return _collection.InsertOneAsync(PersistenceMapper.ToDocument(vehicle));
        }

        /// <inheritdoc />
        public async Task<IEnumerable<Vehicle>> GetAll()
        {
            var documents = await _collection.Find(FilterDefinition<VehicleDocument>.Empty).ToListAsync();
            return documents.ConvertAll(PersistenceMapper.ToDomain);
        }

        /// <inheritdoc />
        public async Task<Vehicle> GetById(VehicleId id)
        {
            ArgumentNullException.ThrowIfNull(id);

            var document = await _collection.Find(vehicle => vehicle.Id == id.Value).FirstOrDefaultAsync();
            return document is null ? null : PersistenceMapper.ToDomain(document);
        }
    }
}
