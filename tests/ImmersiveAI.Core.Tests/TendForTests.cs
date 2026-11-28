using ImmersiveAI.Core.Courtship;

namespace ImmersiveAI.Core.Tests;

/// <summary>The troth hand worded for where she stands (2026.11.28): from readiness on, and for a
/// lover, offering her hand is deliberate and stepping apart is grave.</summary>
public class TendForTests
{
    [Theory]
    [InlineData(CourtshipStage.None)]
    [InlineData(CourtshipStage.Warmth)]
    [InlineData(CourtshipStage.Devotion)]
    [InlineData(CourtshipStage.Wed)]
    public void BelowReadiness_OrWed_TheSharedHandStands(CourtshipStage stage)
    {
        Assert.Same(CourtshipHands.Tend, CourtshipHands.TendFor(stage, lover: false, handOffered: false));
    }

    [Fact]
    public void AHandmaid_KeepsHerOwnHand()
    {
        Assert.Same(CourtshipHands.TendForHandmaid,
            CourtshipHands.TendFor(CourtshipStage.Ready, lover: true, handOffered: true, handmaid: true));
    }

    [Fact]
    public void AtReadiness_CloserIsOfferingHerHand_AndApartIsGrave()
    {
        var hand = CourtshipHands.TendFor(CourtshipStage.Ready, lover: false, handOffered: false);
        Assert.Equal(CourtshipHands.TendCourtship, hand.Name);
        Assert.Contains("offer my hand in marriage", hand.Description);
        Assert.Contains("grave deliberation", hand.Description);
        Assert.Contains("we are not wed", hand.Description);
        Assert.Contains("the seal is wholly theirs", hand.Description);
        Assert.Equal(new[] { "closer", "apart" }, hand.Parameters[0].AllowedValues);
    }

    [Fact]
    public void OnceOffered_SheKnowsIt()
    {
        var hand = CourtshipHands.TendFor(CourtshipStage.Ready, lover: false, handOffered: true);
        Assert.Contains("already been offered", hand.Description);
        Assert.Contains("never suffice", hand.Description);
    }

    [Fact]
    public void ALover_IsTold_ApartEndsTheBond_AndOnlyAfterGraveThought()
    {
        foreach (var stage in new[] { CourtshipStage.Devotion, CourtshipStage.Ready })
        {
            var hand = CourtshipHands.TendFor(stage, lover: true, handOffered: false);
            Assert.StartsWith("I am theirs already", hand.Description);
            Assert.Contains("ends what we have", hand.Description);
            Assert.Contains("never for a passing hurt", hand.Description);
        }
    }

    [Fact]
    public void Betrothed_CloserIsTheWeddingDay()
    {
        var hand = CourtshipHands.TendFor(CourtshipStage.Betrothed, lover: false, handOffered: true);
        Assert.Contains("wedding day", hand.Description);
        Assert.DoesNotContain("already been offered", hand.Description);
    }
}
