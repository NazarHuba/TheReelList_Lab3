using System;
using TheReelLiist.Models;

namespace TheReelLiist.ViewModels
{
    public class MovieViewModel
    {
        private Movie? _movie;
        private bool _isEditing;
        private string _errorMessage = string.Empty;

        public Movie? Movie
        {
            get { return _movie; }
            set { _movie = value; }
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

        public MovieViewModel()
        {
            _movie = null;
            _isEditing = false;
            _errorMessage = string.Empty;
        }

        public void LoadMovie(Movie movie)
        {
            _movie = movie;
            _isEditing = true;
        }

        public void CreateNewMovie(string title, int releaseYear)
        {
            try
            {
                _movie = new Movie(title, releaseYear);
                _isEditing = false;
                _errorMessage = string.Empty;
            }
            catch (ArgumentException ex)
            {
                _errorMessage = ex.Message;
                throw;
            }
        }

        public bool UpdateRating(int newRating)
        {
            try
            {
                if (_movie == null)
                {
                    _errorMessage = "Фільм не завантажено";
                    return false;
                }
                _movie.UpdateRating(newRating);
                return true;
            }
            catch (ArgumentException ex)
            {
                _errorMessage = ex.Message;
                return false;
            }
        }

        public string GetFormattedInfo()
        {
            if (_movie == null) return "Фільм не завантажено";
            return _movie.ToString();
        }
    }
}