using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IAnnouncementRepository
    {
        public Task<AnnouncementDTO> Create_Announcement(AnnouncementDTO objDTO);
        public Task<AnnouncementDTO> Update_Announcement(AnnouncementDTO objDTO);
        public Task<int> Delete_Announcement(int id);
        public Task<IEnumerable<AnnouncementDTO>> GetAll_Annoucement();
        public Task<IEnumerable<AnnouncementDTO>> GetAll_ActiveAnnouncements();
        public Task<IEnumerable<AnnouncementDTO>> GetAll_Active_Public_Announcements();
        public Task<IEnumerable<AnnouncementDTO>> GetAll_Active_Internal_Announcements();
    }
}
