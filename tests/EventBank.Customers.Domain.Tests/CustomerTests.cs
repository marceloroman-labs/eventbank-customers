using EventBank.BuildingBlocks.Domain;
using EventBank.Customers.Domain.Events;

namespace EventBank.Customers.Domain.Tests;

public sealed class CustomerTests
{
    private static readonly CustomerId Ana = new(Guid.Parse("0199c000-0000-7000-8000-000000000001"));
    private static readonly Guid Reviewer = Guid.Parse("0199c000-0000-7000-8000-0000000000ff");
    private static readonly DateOnly Today = new(2026, 10, 15);

    private static Customer Register(DateOnly? birthDate = null) => Customer.Register(
        Ana,
        FullName.Parse("Ana  Ribeiro"),
        "Ana@Example.com",
        Cpf.Parse("529.982.247-25"),
        birthDate ?? new DateOnly(1990, 5, 20),
        PhoneNumber.Parse("(11) 98765-4321"),
        Today);

    [Fact]
    public void Registering_raises_CustomerRegistered_with_normalized_data_and_waits_for_review()
    {
        var customer = Register();

        customer.PendingEvents.ShouldBe([
            new CustomerRegistered(Ana.Value, "Ana Ribeiro", "ana@example.com", "52998224725", new DateOnly(1990, 5, 20), "11987654321"),
        ]);
        customer.Status.ShouldBe(CustomerStatus.PendingReview);
    }

    [Theory]
    [InlineData("529.982.247-24")]
    [InlineData("111.111.111-11")]
    [InlineData("1234")]
    [InlineData(null)]
    public void An_invalid_cpf_is_rejected(string? cpf) =>
        Should.Throw<DomainException>(() => Cpf.Parse(cpf)).Code.ShouldBe("invalid_cpf");

    [Fact]
    public void A_cpf_is_formatted_with_its_punctuation() =>
        Cpf.Parse("52998224725").Formatted.ShouldBe("529.982.247-25");

    [Theory]
    [InlineData("Ana")]
    [InlineData("A Ribeiro")]
    [InlineData("")]
    public void A_full_name_needs_a_first_and_a_last_name(string name) =>
        Should.Throw<DomainException>(() => FullName.Parse(name)).Code.ShouldBe("invalid_name");

    [Fact]
    public void Someone_who_turns_18_tomorrow_cannot_apply() =>
        Should.Throw<DomainException>(() => Register(new DateOnly(2008, 10, 16))).Code.ShouldBe("underage");

    [Fact]
    public void Someone_who_turns_18_today_can_apply() =>
        Register(new DateOnly(2008, 10, 15)).Status.ShouldBe(CustomerStatus.PendingReview);

    [Fact]
    public void Approving_carries_what_the_other_services_need()
    {
        var customer = Register();
        customer.MarkPendingEventsAsCommitted();

        customer.Approve(Reviewer);

        customer.PendingEvents.ShouldBe([new CustomerApproved(Ana.Value, Reviewer, "Ana Ribeiro", "ana@example.com", "52998224725")]);
        customer.Status.ShouldBe(CustomerStatus.Approved);
    }

    [Fact]
    public void Rejecting_requires_a_reason()
    {
        var customer = Register();

        Should.Throw<DomainException>(() => customer.Reject(Reviewer, " no ")).Code.ShouldBe("reason_required");
    }

    [Fact]
    public void An_application_is_reviewed_only_once()
    {
        var customer = Register();
        customer.Reject(Reviewer, "Document photo is unreadable");

        Should.Throw<DomainException>(() => customer.Approve(Reviewer)).Code.ShouldBe("already_reviewed");
        customer.RejectionReason.ShouldBe("Document photo is unreadable");
    }
}
