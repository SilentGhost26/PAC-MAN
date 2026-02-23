using System.Collections.Generic;
using Capstone.Game.Models.db;

namespace Capstone.Game.Repository;

public interface ScoreRepository
{
    /**
     * Insert a record of score
     * return : true if was inserted
     * return : false if was not inserted
     */
    public bool Insert(Score score);
    /**
     * Get all records of score
     * retunr : A list of scores
     */
    public List<Score> GetAll();
}