using System;
using System.Reflection;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Bison.Core.Models;
using Bison.Core.DTOs;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace Bison.Tests.MocksAndStubs;

/*public FakeTaxonRepository : ITaxonRepository {
    public async Task<List<ObservationDTO>> FilterByTaxon(int page, string TaxonId) { throw new NotImplementedException(); }
    public async Taxon ReadTaxonWithID(int id) { throw new NotImplementedException(); }
    public async Task<List<TaxonDTO>> GetAllTaxons () { throw new NotImplementedException(); }
} */