using System.Collections.Generic;
using Capstone.Game.Models.db;

namespace Capstone.Game.Repository;

public interface ScoreRepository
{
    public bool Insert(Score score);
    public List<Score> GetAll();
}