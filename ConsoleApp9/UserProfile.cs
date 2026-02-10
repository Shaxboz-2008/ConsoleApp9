using System;

namespace ConsoleApp9
{
    enum PrivacyLevel { Public, FriendsOnly, Private }

    public class UserProfile
    {
        public string Username;
        public DateTime BirthDate;
        public int FriendsCount;
        public int PostsCount;
        public PrivacyLevel Privacy;

        public int Age => DateTime.Now.Year - BirthDate.Year;

        public UserProfile(string u, DateTime b)
        {
            Username = u;
            BirthDate = b;
        }

        public void AddFriend() => FriendsCount++;
        public void AddPost() => PostsCount++;

        public string GetPublicInfo()
        {
            if (Privacy == PrivacyLevel.Public)
                return $"{Username}, {Age}, Друзей: {FriendsCount}, Постов: {PostsCount}";
            if (Privacy == PrivacyLevel.FriendsOnly)
                return $"{Username}, {Age}";
            return Username;
        }
    }

    public class SocialNetwork
    {
        public List<UserProfile> Users = new List<UserProfile>();

        public UserProfile FindMostActiveUser()
        {
            return Users.OrderByDescending(u =>
                u.FriendsCount == 0 ? 0 : (double)u.PostsCount / u.FriendsCount).First();
        }
    }

}
