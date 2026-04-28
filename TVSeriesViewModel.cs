using System;
using TheReelLiist.Models;

namespace TheReelLiist.ViewModels
{
    public class TVSeriesViewModel
    {
        private TVSeries? _series;
        private bool _isEditing;
        private string _errorMessage = string.Empty;

        public TVSeries? Series
        {
            get { return _series; }
            set { _series = value; }
        }

        public bool IsEditing
        {
            get { return _isEditing; }
            set { _isEditing = value; }
        }

        public string ErrorMessage
        {
            get { return _errorMessage; }
            set { _errorMessage = value ?? string.Empty; }
        }

        public TVSeriesViewModel()
        {
            _series = null;
            _isEditing = false;
            _errorMessage = string.Empty;
        }

        public void LoadSeries(TVSeries series)
        {
            _series = series;
            _isEditing = true;
        }

        public void CreateNewSeries(string title, int startYear, string genre, int totalSeasons)
        {
            try
            {
                _series = new TVSeries(title, startYear, genre, totalSeasons);
                _isEditing = false;
                _errorMessage = string.Empty;
            }
            catch (ArgumentException ex)
            {
                _errorMessage = ex.Message;
                throw;
            }
        }

        public bool UpdateProgress(int season, int episode)
        {
            try
            {
                if (_series == null)
                {
                    _errorMessage = "Серіал не завантажено";
                    return false;
                }
                _series.UpdateProgress(season, episode);
                return true;
            }
            catch (ArgumentException ex)
            {
                _errorMessage = ex.Message;
                return false;
            }
        }

        public bool UpdateRating(int newRating)
        {
            try
            {
                if (_series == null)
                {
                    _errorMessage = "Серіал не завантажено";
                    return false;
                }
                _series.Rating = newRating;
                return true;
            }
            catch (ArgumentException ex)
            {
                _errorMessage = ex.Message;
                return false;
            }
        }

        public double GetProgressPercentage()
        {
            if (_series == null) return 0;
            return _series.GetWatchedPercentage();
        }

        public bool IsOverdue()
        {
            if (_series == null) return false;
            return _series.IsOverdue();
        }

        public int GetWatchStreak()
        {
            if (_series == null) return 0;
            return _series.GetWatchStreak();
        }

        public string GetFormattedInfo()
        {
            if (_series == null) return "Серіал не завантажено";
            
            string info = _series.ToString();
            info += $"\n  Прогрес: {GetProgressPercentage():F1}%";
            
            if (IsOverdue())
            {
                info += "\n  СТАТУС: ПРОСТРОЧЕНО!";
            }
            
            int streak = GetWatchStreak();
            if (streak > 0)
            {
                info += $"\n  Стрік перегляду: {streak} серій";
            }
            
            return info;
        }
    }
}