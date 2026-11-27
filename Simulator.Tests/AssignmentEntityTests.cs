using Model;
using Moq;
using Simulator.Entities.Impl;

namespace Simulator.Tests;

public class AssignmentEntityTests
{
    [Test]
    public void Update_MovingPeriod_IsMoving(
            [Random(0.0, AssignmentEntity.MovingPeriod - 0.1, 10, Distinct = true)] double delta
    ) {
        var assignmentEntity = new AssignmentEntity(new Random()) { Id = 0, Marking = "TestSubject" };
        assignmentEntity.Update(delta);

        Assert.That(assignmentEntity.StateOfMotion, Is.EqualTo(StateOfMotion.Moving));
    }

    [Test]
    public void Update_StationaryPeriod_IsStationary(
            [Random(0.1, AssignmentEntity.StationaryPeriod - 0.1, 10, Distinct = true)] double delta
    ) {
        var assignmentEntity = new AssignmentEntity(new Random()) { Id = 0, Marking = "TestSubject" };
        assignmentEntity.Update(AssignmentEntity.MovingPeriod + delta);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(assignmentEntity.StateOfMotion, Is.EqualTo(StateOfMotion.Stationary));
            Assert.That(assignmentEntity.Velocity, Is.EqualTo(new Vector3D(0, 0, 0)));
        }
    }

    [Test]
    public void Update_VelocityChangeIntervalDelta_VelocityChange(
            [Range(0, AssignmentEntity.MovingPeriod / AssignmentEntity.VelocityChangeInterval - 2)] int intervals
    ) {
        var assignmentEntity = new AssignmentEntity(new Random()) { Id = 0, Marking = "TestSubject" };
        assignmentEntity.Update(
            AssignmentEntity.VelocityChangeInterval / 2.0 + intervals * AssignmentEntity.VelocityChangeInterval
        );

        var preVelocity = assignmentEntity.Velocity;
        assignmentEntity.Update(AssignmentEntity.VelocityChangeInterval);
        var postVelocity = assignmentEntity.Velocity;

        Assert.That(preVelocity, Is.Not.EqualTo(postVelocity));
    }

    [Test]
    public void Update_VelocityChange_ExactlyOneMemberOfVelocityChanged(
            [Random(0, AssignmentEntity.MovingPeriod / AssignmentEntity.VelocityChangeInterval - 1, 10)] int intervals
    ) {
        var assignmentEntity = new AssignmentEntity(new Random()) { Id = 0, Marking = "TestSubject" };
        assignmentEntity.Update(
            AssignmentEntity.VelocityChangeInterval / 2.0 + intervals * AssignmentEntity.VelocityChangeInterval
        );

        var preVelocity = assignmentEntity.Velocity;
        assignmentEntity.Update(AssignmentEntity.VelocityChangeInterval);
        var postVelocity = assignmentEntity.Velocity;

        Assert.That((preVelocity.X == postVelocity.X) ^ (preVelocity.Y == postVelocity.Y), Is.True);
    }

    [Test]
    public void Update_RandomDelta_AlwaysZeroZ([Random(0, 100, 10)] double delta)
    {
        var assignmentEntity = new AssignmentEntity(new Random()) { Id = 0, Marking = "TestSubject" };
        assignmentEntity.Update(delta);

        Assert.That(assignmentEntity.Velocity.Z, Is.EqualTo(0));
    }

    [Test]
    public void Update_RandomDelta_CorrectStateOfMovement([Random(0, 100, 10, Distinct = true)] double delta)
    {
        var normalized = delta % (AssignmentEntity.MovingPeriod + AssignmentEntity.StationaryPeriod);
        var expectedStateOfMotion = normalized >= AssignmentEntity.MovingPeriod ? StateOfMotion.Stationary : StateOfMotion.Moving;

        var assignmentEntity = new AssignmentEntity(new Random()) { Id = 0, Marking = "TestSubject" };
        assignmentEntity.Update(delta);

        Assert.That(assignmentEntity.StateOfMotion, Is.EqualTo(expectedStateOfMotion));
    }

    public static IEnumerable<(double x, double y)> ExampleVectors()
    {
        yield return (0, 0);
        yield return (1, 2);
        yield return (4, -3);
        yield return (-7, -11);
    }

    [Test]
    public void Update_AfterOneDelta_IsAtExpectedPosition(
            [ValueSource(nameof(ExampleVectors))] (double x, double y) delta
    ) {
        var randomMock = new Mock<Random>();
        randomMock.SetupSequence(x => x.NextDouble())
            .Returns((delta.x + 1) / 2)
            .Returns((delta.y + 1) / 2);

        var assignmentEntity = new AssignmentEntity(randomMock.Object) { Id = 0, Marking = "TestSubject" };
        assignmentEntity.Update(1);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Math.Abs(assignmentEntity.Position.X - delta.x), Is.LessThan(1e-10));
            Assert.That(Math.Abs(assignmentEntity.Position.Y - delta.y), Is.LessThan(1e-10));
        }
    }
}