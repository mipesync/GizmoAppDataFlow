using Gizmo.DAL.Contexts;

namespace GizmoAppDataFlow.Interfaces;

public interface IDbContextFactory
{
    DefaultDbContext Create(string connectionStringName);
}