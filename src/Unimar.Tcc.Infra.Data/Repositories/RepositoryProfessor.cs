using Google.Cloud.Firestore;
using Unimar.Tcc.Domain.Entities;
using Unimar.Tcc.Domain.Interfaces.Repositories;

namespace Unimar.Tcc.Infra.Data.Repositories;
public class RepositoryProfessor(FirestoreDb firestoreDb) : IRepositoryProfessor
{
    private const string Collection = "Professors";

    public async Task<Professor?> GetByIdAsync(string id)
    {
        var snap = await firestoreDb.Collection(Collection).Document(id).GetSnapshotAsync();
        if (!snap.Exists)
            return null;

        return new Professor
        {
            Id = snap.Id,
            Nome = snap.GetValue<string>("nome"),
            Email = snap.GetValue<string>("email"),
            Disciplina = snap.GetValue<string>("disciplina")
        };
    }

    public async Task<IList<Professor>> ListAsync()
    {
        var snap = await firestoreDb.Collection(Collection).GetSnapshotAsync();

        return snap.Documents.Select(d => new Professor
        {
            Id = d.Id,
            Nome = d.GetValue<string>("nome"),
            Email = d.GetValue<string>("email"),
            Disciplina = d.GetValue<string>("disciplina")
        }).ToList();
    }

    public async Task<IList<Professor>> ListByNomeAsync(string nome)
    {
        var query = firestoreDb.Collection(Collection)
            .WhereGreaterThanOrEqualTo("nome", nome)
            .WhereLessThanOrEqualTo("nome", nome + "\uf8ff");

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(d => new Professor
        {
            Id = d.Id,
            Nome = d.GetValue<string>("nome"),
            Email = d.GetValue<string>("email"),
            Disciplina = d.GetValue<string>("disciplina")
        }).ToList();
    }

    public async Task<string> AddAsync(Professor Professor)
    {
        var docRef = await firestoreDb.Collection(Collection).AddAsync(new
        {
            nome = Professor.Nome,
            email = Professor.Email,
            disciplina = Professor.Disciplina,
            criadoEm = Timestamp.FromDateTime(DateTime.UtcNow)
        });

        return docRef.Id;
    }

    public async Task UpdateAsync(string id, Professor Professor)
    {
        await firestoreDb.Collection(Collection).Document(id).SetAsync(new
        {
            nome = Professor.Nome,
            email = Professor.Email,
            disciplina = Professor.Disciplina,
        }, SetOptions.MergeAll);
    }

    public async Task DeleteAsync(string id)
    {
        await firestoreDb.Collection(Collection).Document(id).DeleteAsync();
    }

    public async Task<IList<Professor>> ListWhereEqualsAsync(string nome)
    {
        var query = firestoreDb.Collection(Collection)
            .WhereEqualTo("nome", nome);

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(d => new Professor
        {
            Id = d.Id,
            Nome = d.GetValue<string>("nome"),
            Email = d.GetValue<string>("email"),
            Disciplina = d.GetValue<string>("disciplina")
        }).ToList();
    }

    public async Task<IList<Professor>> ListWhereNotEqualsAsync(string nome)
    {
        var query = firestoreDb.Collection(Collection)
            .WhereNotEqualTo("nome", nome);

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(d => new Professor
        {
            Id = d.Id,
            Nome = d.GetValue<string>("nome"),
            Email = d.GetValue<string>("email"),
            Disciplina = d.GetValue<string>("disciplina")
        }).ToList();
    }

    public async Task<IList<Professor>> ListWhereArrayContainsAsync(string nome01, string nome02)
    {
        var query = firestoreDb.Collection(Collection)
            .WhereArrayContains("contatos", new object[] { nome01, nome02 });

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(d => new Professor
        {
            Id = d.Id,
            Nome = d.GetValue<string>("nome"),
            Email = d.GetValue<string>("email"),
            Disciplina = d.GetValue<string>("disciplina")
        }).ToList();
    }

    public async Task<IList<Professor>> ListWhereArrayContainsAnyAsync(string nome01, string nome02)
    {
        var query = firestoreDb.Collection(Collection)
            .WhereArrayContainsAny("contatos", new object[] { nome01, nome02 });

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(d => new Professor
        {
            Id = d.Id,
            Nome = d.GetValue<string>("nome"),
            Email = d.GetValue<string>("email"),
            Disciplina = d.GetValue<string>("disciplina")
        }).ToList();
    }

    public async Task<IList<Professor>> ListOrderAsync()
    {
        var query = firestoreDb.Collection(Collection)
            .OrderBy("nome");

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(d => new Professor
        {
            Id = d.Id,
            Nome = d.GetValue<string>("nome"),
            Email = d.GetValue<string>("email"),
            Disciplina = d.GetValue<string>("disciplina")
        }).ToList();
    }

    public async Task<IList<Professor>> ListOrderDescAsync()
    {
        var query = firestoreDb.Collection(Collection)
            .OrderByDescending("nome");

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(d => new Professor
        {
            Id = d.Id,
            Nome = d.GetValue<string>("nome"),
            Email = d.GetValue<string>("email"),
            Disciplina = d.GetValue<string>("disciplina")
        }).ToList();
    }

    public async Task<IList<Professor>> ListLimitAsync()
    {
        var query = firestoreDb.Collection(Collection)
            .Limit(5);

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(d => new Professor
        {
            Id = d.Id,
            Nome = d.GetValue<string>("nome"),
            Email = d.GetValue<string>("email"),
            Disciplina = d.GetValue<string>("disciplina")
        }).ToList();
    }

    public async Task<IList<Professor>> ListLimitAndOrderAsync()
    {
        var query = firestoreDb.Collection(Collection)
            .OrderBy("nome")
            .Limit(10);

        var snap = await query.GetSnapshotAsync();

        return snap.Documents.Select(d => new Professor
        {
            Id = d.Id,
            Nome = d.GetValue<string>("nome"),
            Email = d.GetValue<string>("email"),
            Disciplina = d.GetValue<string>("disciplina")
        }).ToList();
    }
}
