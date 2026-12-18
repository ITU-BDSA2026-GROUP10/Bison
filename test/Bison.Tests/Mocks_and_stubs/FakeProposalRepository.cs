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
    List <ProposalDTO> proposaltDTO = new List<ProposalDTO>();
    List <TaxonDTO> taxonDTO = new List<TaxonDTO>();
    public async Task<int> AddProposals(Proposal proposal)
    {
        ProposalDTO propdto = new ProposalDTO {PostId = proposal.PostId, AuthorName = proposal.Author.Name, Text = "", TimeStamp = proposal.TimeStamp.ToString(), Taxon = ""};
        proposaltDTO.Add(propdto);
        if (proposal.Taxon != null)
        {
            TaxonDTO dto = new TaxonDTO{dwc_TaxonID = proposal.Taxon.dwc_TaxonID, VernacularName = proposal.Taxon.VernacularName};
            taxonDTO.Add(dto);
        }
        return propdto.PostId;
    }
    public Taxon ReadTaxFromDWCName(string TaxonDWC)
    {
        foreach (TaxonDTO tax in taxonDTO)
        {
            if (tax.dwc_TaxonID == TaxonDWC)
            {
                Taxon taxon = new Taxon{TaxonId = 0, dwc_TaxonID = tax.dwc_TaxonID, VernacularName = tax.VernacularName};
                return taxon;
            }
        }
        return null;
    }
    public Taxon ReadTaxFromVernacularName(string VernacularName) 
    { 
        foreach (TaxonDTO tax in taxonDTO)
        {
            if (tax.VernacularName == VernacularName)
            {
                Taxon taxon = new Taxon{TaxonId = 0, dwc_TaxonID = tax.dwc_TaxonID, VernacularName = tax.VernacularName};
                return taxon;
            }
        }
        return null; 
    }
    public async Task<List<ProposalDTO>> ReadProposalsWithID(int ID)
    {
        List <ProposalDTO> result = new List<ProposalDTO>();
        foreach (ProposalDTO prop in proposaltDTO)
        {
            if (prop.PostId == ID)
            {
                result.Add(prop);
            }
        }
        return result;
    }
    public async Task<List<ProposalDTO>> ReadProposalsByAuthor(string author, int page)
    {
        List <ProposalDTO> result = new List<ProposalDTO>();
        foreach (ProposalDTO prop in proposaltDTO)
        {
            if (prop.AuthorName == author)
            {
                result.Add(prop);
            }
        }
        return result;
    }
    public List<ProposalDTO> GetProposalDTOs(List<Proposal> queryResult)
    { 
        throw new NotImplementedException(); 
    }

    public Task DeleteProposalsByAuthor(string author, int page)
    {
        throw new NotImplementedException(); 
    }
}