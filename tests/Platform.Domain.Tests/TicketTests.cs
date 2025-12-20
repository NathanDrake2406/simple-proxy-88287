using Platform.Domain.Entities;
using Platform.Domain.Enums;

namespace Platform.Domain.Tests;

public class TicketTests
{
    [Fact]
    public void Transition_ToInProgress_FromOpen_ShouldSucceed()
    {
        // Arrange
        var ticket = CreateTicket();

        // Act
        ticket.Transition(TicketStatus.InProgress);

        // Assert
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void Transition_ToResolved_FromInProgress_ShouldSucceed()
    {
        // Arrange
        var ticket = CreateTicket();
        ticket.Transition(TicketStatus.InProgress);

        // Act
        ticket.Transition(TicketStatus.Resolved);

        // Assert
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.NotNull(ticket.ResolvedAt);
    }

    [Fact]
    public void Transition_ToClosed_FromResolved_ShouldSucceed()
    {
        // Arrange
        var ticket = CreateTicket();
        ticket.Transition(TicketStatus.InProgress);
        ticket.Transition(TicketStatus.Resolved);

        // Act
        ticket.Transition(TicketStatus.Closed);

        // Assert
        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.NotNull(ticket.ClosedAt);
    }

    [Fact]
    public void Transition_ToClosed_WithoutResolving_ShouldThrowException()
    {
        // Arrange
        var ticket = CreateTicket();
        ticket.Transition(TicketStatus.InProgress);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            ticket.Transition(TicketStatus.Closed));
        
        Assert.Equal("Ticket must be resolved before it can be closed", exception.Message);
    }

    [Fact]
    public void Transition_ReopenClosed_ShouldThrowException()
    {
        // Arrange
        var ticket = CreateTicket();
        ticket.Transition(TicketStatus.InProgress);
        ticket.Transition(TicketStatus.Resolved);
        ticket.Transition(TicketStatus.Closed);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            ticket.Transition(TicketStatus.Open));
        
        Assert.Equal("Cannot reopen a closed ticket", exception.Message);
    }

    [Fact]
    public void Transition_UpdatesTimestamp()
    {
        // Arrange
        var ticket = CreateTicket();
        var originalUpdatedAt = ticket.UpdatedAt;

        // Wait a tiny bit to ensure timestamp difference
        Thread.Sleep(10);

        // Act
        ticket.Transition(TicketStatus.InProgress);

        // Assert
        Assert.True(ticket.UpdatedAt > originalUpdatedAt);
    }

    [Fact]
    public void Assign_UpdatesAssigneeAndTimestamp()
    {
        // Arrange
        var ticket = CreateTicket();
        var assigneeId = Guid.NewGuid();
        var originalUpdatedAt = ticket.UpdatedAt;

        // Wait a tiny bit
        Thread.Sleep(10);

        // Act
        ticket.Assign(assigneeId);

        // Assert
        Assert.Equal(assigneeId, ticket.AssigneeId);
        Assert.True(ticket.UpdatedAt > originalUpdatedAt);
    }

    private static Ticket CreateTicket()
    {
        return new Ticket
        {
            Id = Guid.NewGuid(),
            OrganisationId = Guid.NewGuid(),
            TicketNumber = 1,
            Title = "Test Ticket",
            Description = "Test Description",
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CreatedById = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}
