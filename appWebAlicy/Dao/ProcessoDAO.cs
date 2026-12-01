
using appWebAlicy.Configs;
using AppWebAlicy.Model;

namespace appWebAlicy.DAO;

public class ProcessoDAO
{
    private readonly Conexao _conexao;

    public ProcessoDAO(Conexao conexao)
    {
        _conexao = conexao;
    }

    public List<Processo> Listar()
    {
        var processos = new List<Processo>();

        using var con = _conexao.GetConnection();

        const string sql = @"
            SELECT id, numero_pro, data_pro,
                   interessado_pro, assunto_pro,
                   descricao_pro, situacao_pro
            FROM processos
            ORDER BY data_pro DESC, id DESC";

        using var comando = con.CreateCommand();
        comando.CommandText = sql;

        using var leitor = comando.ExecuteReader();

        while (leitor.Read())
        {
            processos.Add(new Processo
            {
                Id = leitor.GetInt32("id"),
                Numero = leitor.GetString("numero_pro"),
                Data = DateOnly.FromDateTime(leitor.GetDateTime("data_pro")),
                Interessado = leitor.GetString("interessado_pro"),
                Assunto = leitor.GetString("assunto_pro"),
                Descricao = DAOHelper.GetString(leitor, "descricao_pro"),
                Situacao = leitor.GetString("situacao_pro")
            });
        }

        return processos;
    }

    public void Inserir(Processo processo)
    {
        using var con = _conexao.GetConnection();

        const string sql = @"
            INSERT INTO processos
                (numero_pro, data_pro, interessado_pro,
                 assunto_pro, descricao_pro, situacao_pro)
            VALUES
                (@numero, @data, @interessado,
                 @assunto, @descricao, @situacao)";

        using var comando = con.CreateCommand();
        comando.CommandText = sql;

        comando.Parameters.AddWithValue("@numero", processo.Numero);
        comando.Parameters.AddWithValue("@data",
            processo.Data!.Value.ToDateTime(TimeOnly.MinValue));
        comando.Parameters.AddWithValue("@interessado", processo.Interessado);
        comando.Parameters.AddWithValue("@assunto", processo.Assunto);
        comando.Parameters.AddWithValue("@descricao", processo.Descricao);
        comando.Parameters.AddWithValue("@situacao", processo.Situacao);

        comando.ExecuteNonQuery();
    }

    public Processo? ObterPorId(int id)
    {
        using var con = _conexao.GetConnection();

        const string sql = @"SELECT id, numero_pro, data_pro,
            interessado_pro, assunto_pro, descricao_pro, situacao_pro
            FROM processos
            WHERE id = @id";

        using var comando = con.CreateCommand();
        comando.CommandText = sql;
        comando.Parameters.AddWithValue("@id", id);

        using var leitor = comando.ExecuteReader();

        if (!leitor.Read())
        {
            return null;
        }

        return new Processo
        {
            Id = leitor.GetInt32("id"),
            Numero = leitor.GetString("numero_pro"),
            Data = DateOnly.FromDateTime(leitor.GetDateTime("data_pro")),
            Interessado = leitor.GetString("interessado_pro"),
            Assunto = leitor.GetString("assunto_pro"),
            Descricao = DAOHelper.GetString(leitor, "descricao_pro"),
            Situacao = leitor.GetString("situacao_pro")
        };
    }

    public void Atualizar(Processo processo)
    {
        using var con = _conexao.GetConnection();

        const string sql = @"UPDATE processos
            SET numero_pro = @numero,
                data_pro = @data,
                interessado_pro = @interessado,
                assunto_pro = @assunto,
                descricao_pro = @descricao,
                situacao_pro = @situacao
            WHERE id = @id";

        using var comando = con.CreateCommand();
        comando.CommandText = sql;

        comando.Parameters.AddWithValue("@numero", processo.Numero);
        comando.Parameters.AddWithValue("@data",
            processo.Data!.Value.ToDateTime(TimeOnly.MinValue));
        comando.Parameters.AddWithValue("@interessado", processo.Interessado);
        comando.Parameters.AddWithValue("@assunto", processo.Assunto);
        comando.Parameters.AddWithValue("@descricao", processo.Descricao);
        comando.Parameters.AddWithValue("@situacao", processo.Situacao);
        comando.Parameters.AddWithValue("@id", processo.Id);

        comando.ExecuteNonQuery();
    }

    public void Excluir(int id)
    {
        using var con = _conexao.GetConnection();

        const string sql = "DELETE FROM processos WHERE id = @id";

        using var comando = con.CreateCommand();
        comando.CommandText = sql;
        comando.Parameters.AddWithValue("@id", id);

        comando.ExecuteNonQuery();
    }
}
