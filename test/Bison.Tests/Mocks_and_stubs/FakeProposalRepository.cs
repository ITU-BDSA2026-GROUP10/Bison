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

public class FakeProposalRepository : IProposalRepository
{
    public async Task<int> AddProposals(Proposal proposal) { throw new NotImplementedException(); }
    public Taxon ReadTaxFromDWCName(string TaxonDWC) { throw new NotImplementedException(); }
    public Taxon ReadTaxFromVernacularName(string VernacularName) { throw new NotImplementedException(); }
    public async Task<List<ProposalDTO>> ReadProposalsWithID(int ID) { throw new NotImplementedException(); }
    public async Task<List<ProposalDTO>> ReadProposalsByAuthor(string author, int page) { throw new NotImplementedException(); }
    public List<ProposalDTO> GetProposalDTOs(List<Proposal> queryResult){ throw new NotImplementedException(); }
}