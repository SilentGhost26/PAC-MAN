using System;
using System.Collections.Generic;
using Capstone.Game.Models.db;
using Microsoft.Data.Sqlite;

namespace Capstone.Game.Repository.impl;

public class ScoreRepositoryImpl : ScoreRepository
{
    private static ScoreRepositoryImpl? _repository;
    private static string _database = "Data Source=Game/Files/db/database.db";
    
    private ScoreRepositoryImpl() {}
    
    public static ScoreRepositoryImpl GetRepository()
    {
        if (_repository == null)
        {
            _repository = new ScoreRepositoryImpl();
            InitializeTable();
        }

        return _repository;
    }
    
    /**
     * Initialize the table on the database if it doesn't exist
     */
    private static void InitializeTable()
    {   
        using var connection = new SqliteConnection(_database);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Score (
                        id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        score INTEGER NOT NULL,
                        user_name TEXT NOT NULL,
                        created_at TEXT NOT NULL)";
        command.ExecuteNonQuery();
    }

    /**
     * Insert a record on sqlite
     */
    public bool Insert(Score score)
    {
        using var connection = new SqliteConnection(_database);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
                        INSERT INTO Score (score, user_name, created_at)
                        VALUES ($score, $user_name, $created_at)";
        command.Parameters.AddWithValue("$score", score.ScoreValue);
        command.Parameters.AddWithValue("$user_name", score.UserName);
        command.Parameters.AddWithValue("$created_at", score.DateTime.ToString("yyyy-MM-dd HH:mm:ss"));

        int affectedRows = command.ExecuteNonQuery();
        return affectedRows > 0;
    }

    /**
     * Get all records from the sqlite database
     */
    public List<Score> GetAll()
    {
        List<Score> list = new List<Score>();
        using var connection = new SqliteConnection(_database);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT id, score, user_name, created_at FROM Score";

        var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Score
            {
                Id = reader.GetInt32(0),
                ScoreValue = reader.GetInt32(1),
                UserName = reader.GetString(2),
                DateTime = DateTime.ParseExact(reader.GetString(3), "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)
            });
        }

        return list;
    }
}