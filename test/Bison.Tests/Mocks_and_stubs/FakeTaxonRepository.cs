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

public class FakeTaxonRepository : ITaxonRepository {
    List <ObservationDTO> obsDTO = new List<ObservationDTO>();
    public async Task<List<ObservationDTO>> FilterByTaxon(int page, string TaxonId)
    {
        List<ObservationDTO> result = new List<ObservationDTO>();
        foreach (ObservationDTO dto in obsDTO)
        {
            if(dto.Taxon.dwc_TaxonID == TaxonId)
            {
                result.Add(dto);
            }
        }
        return result;
    }
    public Taxon ReadTaxonWithID(int id) { throw new NotImplementedException (); }
    public async Task<List<TaxonDTO>> GetAllTaxons ()
    {
        List<TaxonDTO> result = new List<TaxonDTO>();

        foreach (ObservationDTO obs in obsDTO)
        {
            TaxonDTO dto = new TaxonDTO {dwc_TaxonID = obs.Taxon.dwc_TaxonID, VernacularName = obs.Taxon.VernacularName};
            result.Add(dto);
        }
        return result;
    }
} 