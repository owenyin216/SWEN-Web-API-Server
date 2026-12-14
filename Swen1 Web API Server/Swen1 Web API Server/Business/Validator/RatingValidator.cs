using Semester_Projekt.Data_Access;
using Semester_Projekt.Models;

namespace Swen1_Web_API_Server.Business.Validator
{
    public class RatingValidator
    {
        public void Validate_Rating(Ratings rating)
        {
            if (rating == null)
            {
                throw new Exception("Die Bewertung existiert nicht.");
            }

            if (rating.Rating < 1 || rating.Rating > 5)
            {
                throw new Exception("Die Bewertung muss zwischen 1 und 5 Sternen liegen.");
            }

            if(rating.Post_Id<0)
            {
                throw new Exception("Die Post existiert nicht.");
            }

            if (rating.User_Id < 0)
            {
                throw new Exception("Die User existiert nicht.");
            }

        }

        public void Validate_Create(Ratings ratings)
        {

            var user = _userRepository.GetUserByID(ratings.User_Id);
            if (user == null)
            {
                throw new Exception("Der angebende Benutzer existiert nicht oder ist nicht berechtigt.");
            }

            var post = _postRepository.GetPostByID(ratings.Post_Id);
            if (post == null)
            {
                throw new Exception("Der zu bewertende Post existiert nicht.");
            }
        }
    }
}
