using StartupMarketApp.Data.Enums;

namespace StartupMarketApp.Data.Entities;

public class Notification:BaseEntity
{	
	public string SenderId { get; set; } // Bildirimi gönderen kişi
	public string SenderName { get; set; }
	public string ReceiverId { get; set; } // Bildirimi alan kişi
	public string ReceiverName { get; set; }

	public NotificationType Type { get; set; } // Bildirim türü
	public string? RelatedEntityId { get; set; } // İlgili startup veya entity ID’si
	public string? RelatedEntityName { get; set; }

	public bool Pending { get; set; } = false;

	public string? Message { get; set; } // Ekstra mesaj (isteğe bağlı)
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Bildirim zamanı
	public bool IsAccepted { get; set; } = false; // Kabul edilmiş mi?
	public bool IsRead { get; set; } = false; // Okunmuş mu?
}
