using System;
using System.Collections.Generic;
using System.Linq;
using Capstone.Game.dto;
using Capstone.Game.Models.db;
using Capstone.Game.Repository;
using Capstone.Game.Repository.impl;

namespace Capstone.Game.services;

public class ScoreService
{
    private ScoreRepository _repository;

    public ScoreService()
    {
        _repository = ScoreRepositoryImpl.GetRepository();
    }

    /**
     * Save the score in the database
     * dto : The score information that will be saved
     * return : true if was saved
     * return : false if was not saved
     */
    public bool SaveScore(ScoreDto dto)
    {
        if (dto.ScoreValue <= 0 || string.IsNullOrEmpty(dto.UserName))
        {
            return false;
        }
        
        Score score = new Score
        {
            ScoreValue = dto.ScoreValue,
            UserName = dto.UserName,
            DateTime = DateTime.Now
        };
        return _repository.Insert(score);
    }

    /**
     * Get all scores from the database
     * return : A list of scoreDto
     */
    public List<ScoreDto> GetAllScore()
    {
        var scores = _repository.GetAll();
        return scores.Select(s => new ScoreDto
        {
            Id = s.Id,
            ScoreValue = s.ScoreValue,
            UserName = s.UserName,
            DateTime = s.DateTime
        })
        .OrderByDescending(s => s.ScoreValue)
        .ToList();
    }

    /**
     * Get the highest score of the database
     * return : the highest value
     */
    public int GetHighestScore()
    {
        var scores = _repository.GetAll();
        if (scores.Count == 0)
        {
            return 0;
        }
        return scores.Select(s => s.ScoreValue)
            .Max();
    }
}