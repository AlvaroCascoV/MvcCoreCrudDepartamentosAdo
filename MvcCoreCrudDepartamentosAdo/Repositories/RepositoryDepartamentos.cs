using Microsoft.Data.SqlClient;
using MvcCoreCrudDepartamentosAdo.Models;
using System.Data;

namespace MvcCoreCrudDepartamentosAdo.Repositories
{
    public class RepositoryDepartamentos
    {
        private SqlConnection cn;
        private SqlCommand com;
        private SqlDataReader reader;

        public RepositoryDepartamentos()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            string sql = "select * from DEPT";
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<Departamento> departamentos = new List<Departamento>();
            while (await this.reader.ReadAsync())
            {
                Departamento dept = new Departamento();
                dept.deptNo = int.Parse(this.reader["DEPT_NO"].ToString());
                dept.dNombre = this.reader["DNOMBRE"].ToString();
                dept.localidad = this.reader["LOC"].ToString();
                departamentos.Add(dept);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return departamentos;
        }

        public async Task<Departamento> FindDepartamentoAsync(int deptNo)
        {
            string sql = "select * from DEPT where DEPT_NO=@deptNo";
            this.com.Parameters.AddWithValue("@deptNo", deptNo);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            Departamento dept = new Departamento();
            await this.reader.ReadAsync();
            dept.deptNo = int.Parse(this.reader["DEPT_NO"].ToString());
            dept.dNombre = this.reader["DNOMBRE"].ToString();
            dept.localidad = this.reader["LOC"].ToString();
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return dept;
        }

        public async Task InsertDepartamentoAsync(int deptNo, string dNombre, string localidad)
        {
            string sql = "insert into DEPT values(@deptNo, @dNombre, @localidad)";
            this.com.Parameters.AddWithValue("@deptNo", deptNo);
            this.com.Parameters.AddWithValue("@dNombre", dNombre);
            this.com.Parameters.AddWithValue("@localidad", localidad);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task UpdateDepartamentoAsync(int deptNo, string dNombre, string localidad)
        {
            string sql = "update DEPT set DEPT_NO=@deptNo, DNOMBRE=@dNombre, LOC=@localidad where DEPT_NO=@deptNo";
            this.com.Parameters.AddWithValue("@deptNo", deptNo);
            this.com.Parameters.AddWithValue("@dNombre", dNombre);
            this.com.Parameters.AddWithValue("@localidad", localidad);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task DeleteDepartamentoAsync(int deptNo)
        {
            string sql = "delete from DEPT where DEPT_NO=@deptno";
            this.com.Parameters.AddWithValue("@deptNo", deptNo);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
    }
}
