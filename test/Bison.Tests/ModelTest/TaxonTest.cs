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
        rootTaxon = new Taxon{Parent = null};
        childTaxon = new Taxon{Parent = rootTaxon};
        grandChildTaxon = new Taxon{Parent = childTaxon};
        unrelatedTaxon = new Taxon {Parent = null};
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