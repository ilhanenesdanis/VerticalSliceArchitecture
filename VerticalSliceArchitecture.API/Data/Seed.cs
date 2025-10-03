using System;
using MongoDB.Driver;
using VerticalSliceArchitecture.API.Domain;
using VerticalSliceArchitecture.API.Services;

namespace VerticalSliceArchitecture.API.Data;

public sealed class Seed(IMongoService mongoService)
{
    private readonly IMongoService _mongoService = mongoService;

    public void SeedData()
    {
        IMongoCollection<Game> gameCollection = _mongoService.GetCollection<Game>();
    }
}
