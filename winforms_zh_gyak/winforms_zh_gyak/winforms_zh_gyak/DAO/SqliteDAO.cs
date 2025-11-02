using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using winforms_zh_gyak.Model;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace winforms_zh_gyak.DAO
{
    public class SqliteDAO : InterfaceDao
    {
        /*
        create table magashegyi_VadRezervatum(
        id integer NOT NULL PRIMARY KEY AUTOINCREMENT,
        species text NOT NULL,
        age integer NOT NULL,
        weight REAL NOT NULL,
        gender text NOT NULL,
        name text NOT NULL
        );*/

        string connectionString = @"Data Source=D:\Medveczky_Norbert\Egyetem\5_felev\alkfejl2\winforms_zh_gyak\winforms_zh_gyak\winforms_zh_gyak\Database\vadrezervatum.db";

        public bool AddAllat(Allat allat)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "insert into magashegyi_VadRezervatum (species, age, weight, gender, name)" + "values (@a, @b, @c, @d, @e);";

            command.Parameters.Add("a", SqliteType.Text).Value = allat.Faj;
            command.Parameters.Add("b", SqliteType.Integer).Value = allat.Eletkor;
            command.Parameters.Add("c", SqliteType.Real).Value = allat.Tomeg;
            command.Parameters.Add("d", SqliteType.Text).Value = allat.Nem;
            command.Parameters.Add("e", SqliteType.Text).Value = allat.Nev;

            int affectedRows = command.ExecuteNonQuery();
            if (affectedRows != 1)
            {
                return false;
            }
            return true;

            throw new NotImplementedException();
        }

        public Allat GetAllat(int allatId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Allat> GetAllatok()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "select * from magashegyi_VadRezervatum;";

            var allatok = new List<Allat>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                Allat allat = new Allat
                {
                    ID = reader.GetInt32(0),
                    Faj = reader.GetString(1),
                    Eletkor = reader.GetInt32(2),
                    Tomeg = reader.GetDouble(3),
                    Nem = reader.GetString(4),
                    Nev = reader.GetString(5)
                };
                allatok.Add(allat);
            }
            return allatok;

            throw new NotImplementedException();
        }

        public bool ModifyAllat(Allat allat)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "update magashegyi_VadRezervatum" + "set (species=@a, age=@b, weight=@c, gender=@d, name=@e)" + "where id=@f;";

            command.Parameters.Add("a", SqliteType.Text).Value = allat.Faj;
            command.Parameters.Add("b", SqliteType.Integer).Value = allat.Eletkor;
            command.Parameters.Add("c", SqliteType.Real).Value = allat.Tomeg;
            command.Parameters.Add("d", SqliteType.Text).Value = allat.Nem;
            command.Parameters.Add("e", SqliteType.Text).Value = allat.Nev;

            command.Parameters.Add("f", SqliteType.Integer).Value = allat.ID;

            bool ret = true;

            try 
            {
                command.ExecuteNonQuery();    
            }
            catch (Exception e)
            {
                ret = false;
            }
            connection.Close();
            return ret;

            throw new NotImplementedException();
        }
    }
}
