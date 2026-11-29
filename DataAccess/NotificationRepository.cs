using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class NotificationSqlEntityMapper : ISqlEntityMapper<Notification>
    {
        internal const string Columns =
            "NotificationId, UserId, Title, Message, Type, IsRead, ActionUrl, CreatedAt";

        public string SelectAllSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Notifications ORDER BY CreatedAt DESC, NotificationId DESC;"; }
        }

        public string SelectByIdSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Notifications WHERE NotificationId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.Notifications (UserId, Title, Message, Type, IsRead, ActionUrl)
                         VALUES (@UserId, @Title, @Message, @Type, @IsRead, @ActionUrl);
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.Notifications
                         SET Title = @Title,
                             Message = @Message,
                             Type = @Type,
                             IsRead = @IsRead,
                             ActionUrl = @ActionUrl
                         WHERE NotificationId = @NotificationId;";
            }
        }

        public string DeleteSql
        {
            get { return "DELETE FROM dbo.Notifications WHERE NotificationId = @Id;"; }
        }

        public Notification Map(IDataRecord record)
        {
            return new Notification
            {
                NotificationId = record.GetInt32Value("NotificationId"),
                UserId = record.GetNullableInt32("UserId"),
                Title = record.GetStringValue("Title"),
                Message = record.GetStringValue("Message"),
                Type = record.GetStringValue("Type") ?? "System",
                IsRead = record.GetBooleanValue("IsRead"),
                ActionUrl = record.GetStringValue("ActionUrl"),
                CreatedAt = record.GetDateTimeValue("CreatedAt")
            };
        }

        public void AddInsertParameters(SqlCommand command, Notification entity)
        {
            command.AddNullableIntParameter("@UserId", entity.UserId);
            command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = (entity.Title ?? string.Empty).Trim();
            command.Parameters.Add("@Message", SqlDbType.NVarChar, 500).Value = (entity.Message ?? string.Empty).Trim();
            command.Parameters.Add("@Type", SqlDbType.NVarChar, 30).Value =
                string.IsNullOrWhiteSpace(entity.Type) ? "System" : entity.Type.Trim();
            command.Parameters.Add("@IsRead", SqlDbType.Bit).Value = entity.IsRead;
            command.AddNullableStringParameter("@ActionUrl", 255, entity.ActionUrl);
        }

        public void AddUpdateParameters(SqlCommand command, Notification entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@NotificationId", SqlDbType.Int).Value = entity.NotificationId;
        }
    }

    public sealed class NotificationRepository : GenericRepository<Notification>
    {
        public NotificationRepository() : base(new NotificationSqlEntityMapper()) { }
        public NotificationRepository(DatabaseService db) : base(db, new NotificationSqlEntityMapper()) { }

        public IList<Notification> GetForUser(int? userId, bool unreadOnly = false, int top = 50)
        {
            return Db.ExecuteReader(
                @"SELECT TOP (@Top) " + NotificationSqlEntityMapper.Columns + @"
                  FROM dbo.Notifications
                  WHERE (@UserId IS NULL OR UserId IS NULL OR UserId = @UserId)
                    AND (@UnreadOnly = 0 OR IsRead = 0)
                  ORDER BY CreatedAt DESC, NotificationId DESC;",
                Mapper.Map,
                cmd =>
                {
                    cmd.Parameters.Add("@Top", SqlDbType.Int).Value = top > 0 ? top : 50;
                    cmd.AddNullableIntParameter("@UserId", userId);
                    cmd.Parameters.Add("@UnreadOnly", SqlDbType.Bit).Value = unreadOnly;
                },
                operationName: "NotificationRepository.GetForUser");
        }

        public int GetUnreadCount(int? userId)
        {
            object count = Db.ExecuteScalar(
                @"SELECT COUNT(*)
                  FROM dbo.Notifications
                  WHERE IsRead = 0
                    AND (@UserId IS NULL OR UserId IS NULL OR UserId = @UserId);",
                cmd => cmd.AddNullableIntParameter("@UserId", userId),
                operationName: "NotificationRepository.GetUnreadCount");
            return Convert.ToInt32(count);
        }

        public bool MarkAsRead(int notificationId, int? userId = null)
        {
            int affected = Db.ExecuteNonQuery(
                @"UPDATE dbo.Notifications
                  SET IsRead = 1
                  WHERE NotificationId = @NotificationId
                    AND (@UserId IS NULL OR UserId IS NULL OR UserId = @UserId);",
                cmd =>
                {
                    cmd.Parameters.Add("@NotificationId", SqlDbType.Int).Value = notificationId;
                    cmd.AddNullableIntParameter("@UserId", userId);
                },
                operationName: "NotificationRepository.MarkAsRead");
            return affected > 0;
        }

        public int MarkAllAsRead(int? userId = null)
        {
            return Db.ExecuteNonQuery(
                @"UPDATE dbo.Notifications
                  SET IsRead = 1
                  WHERE IsRead = 0
                    AND (@UserId IS NULL OR UserId IS NULL OR UserId = @UserId);",
                cmd => cmd.AddNullableIntParameter("@UserId", userId),
                operationName: "NotificationRepository.MarkAllAsRead");
        }
    }
}
