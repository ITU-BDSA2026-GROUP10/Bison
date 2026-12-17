using System;
using System.Reflection;
using Bison.Core.Models;

namespace Bison.Tests.ModelTest;

public class TaxonTest
{
    Taxon rootTaxon;
    Taxon childTaxon;
    Taxon grandChildTaxon;
    Taxon unrelatedTaxon;
    public TaxonTest()
    {
        rootTaxon = new Taxon{TaxonId = 1, dwc_TaxonID = "", Parent = null};
        childTaxon = new Taxon{TaxonId = 2, dwc_TaxonID = " ", Parent = rootTaxon};
        grandChildTaxon = new Taxon{TaxonId = 3, dwc_TaxonID = "  ", Parent = childTaxon};
        unrelatedTaxon = new Taxon {TaxonId = 4, dwc_TaxonID = "   ", Parent = null};
    }
    [Fact]
    public void ATaxonIsASubtaxonOfItsParent()
    {
        Assert.True(childTaxon.isSubTaxon(rootTaxon));
    }
    
    [Fact]
    public void ATaxonIsASubtaxonOfItsGrandParent()
    {
        Assert.True(grandChildTaxon.isSubTaxon(rootTaxon));
    }
    
    [Fact]
    public void ATaxonIsASubtaxonOfItself()
    {
        Assert.True(rootTaxon.isSubTaxon(rootTaxon));
    }
    
    [Fact]
    public void ATaxonIsNotASubtaxonOfItsChild()
    {
        Assert.False(rootTaxon.isSubTaxon(childTaxon));
    }
    
    [Fact]
    public void ATaxonIsNotASubtaxonOfItsAnUnrelatedTaxon()
    {
        Assert.False(childTaxon.isSubTaxon(unrelatedTaxon));
    }
}