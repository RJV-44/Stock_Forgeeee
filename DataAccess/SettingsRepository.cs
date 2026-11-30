using System;
using System.Data;
using System.Data.SqlClient;
using Stock_Forgeeee.Models;

namespace Stock_Forgeeee.DataAccess
{
    internal sealed class SettingsSqlEntityMapper : ISqlEntityMapper<StoreSettings>
    {
        private const string Columns =
            "SettingId, BusinessName, BusinessPhone, BusinessEmail, Address, City, State, " +
            "PostalCode, Gstin, CurrencySymbol, DefaultTaxRate, UpdatedAt";

        public string SelectAllSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Settings ORDER BY SettingId;"; }
        }

        public string SelectByIdSql
        {
            get { return "SELECT " + Columns + " FROM dbo.Settings WHERE SettingId = @Id;"; }
        }

        public string InsertSql
        {
            get
            {
                return @"INSERT INTO dbo.Settings
                         (BusinessName, BusinessPhone, BusinessEmail, Address, City, State,
                          PostalCode, Gstin, CurrencySymbol, DefaultTaxRate, UpdatedAt)
                         VALUES
                         (@BusinessName, @BusinessPhone, @BusinessEmail, @Address, @City, @State,
                          @PostalCode, @Gstin, @CurrencySymbol, @DefaultTaxRate, GETDATE());
                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
            }
        }

        public string UpdateSql
        {
            get
            {
                return @"UPDATE dbo.Settings
                         SET BusinessName = @BusinessName,
                             BusinessPhone = @BusinessPhone,
                             BusinessEmail = @BusinessEmail,
                             Address = @Address,
                             City = @City,
                             State = @State,
                             PostalCode = @PostalCode,
                             Gstin = @Gstin,
                             CurrencySymbol = @CurrencySymbol,
                             DefaultTaxRate = @DefaultTaxRate,
                             UpdatedAt = GETDATE()
                         WHERE SettingId = @SettingId;";
            }
        }

        public string DeleteSql
        {
            get { return "DELETE FROM dbo.Settings WHERE SettingId = @Id;"; }
        }

        public StoreSettings Map(IDataRecord record)
        {
            return new StoreSettings
            {
                SettingId = record.GetInt32Value("SettingId"),
                BusinessName = record.GetStringValue("BusinessName"),
                BusinessPhone = record.GetStringValue("BusinessPhone"),
                BusinessEmail = record.GetStringValue("BusinessEmail"),
                Address = record.GetStringValue("Address"),
                City = record.GetStringValue("City"),
                State = record.GetStringValue("State"),
                PostalCode = record.GetStringValue("PostalCode"),
                Gstin = record.GetStringValue("Gstin"),
                CurrencySymbol = NormalizeCurrencySymbol(record.GetStringValue("CurrencySymbol")),
                DefaultTaxRate = record.GetDecimalValue("DefaultTaxRate", 18.00m),
                UpdatedAt = record.GetDateTimeValue("UpdatedAt")
            };
        }

        public void AddInsertParameters(SqlCommand command, StoreSettings entity)
        {
            command.Parameters.Add("@BusinessName", SqlDbType.NVarChar, 150).Value = (entity.BusinessName ?? string.Empty).Trim();
            command.Parameters.Add("@BusinessPhone", SqlDbType.NVarChar, 25).Value = (entity.BusinessPhone ?? string.Empty).Trim();
            command.Parameters.Add("@BusinessEmail", SqlDbType.NVarChar, 100).Value = (entity.BusinessEmail ?? string.Empty).Trim();
            command.AddNullableStringParameter("@Address", 255, entity.Address);
            command.AddNullableStringParameter("@City", 50, entity.City);
            command.AddNullableStringParameter("@State", 50, entity.State);
            command.AddNullableStringParameter("@PostalCode", 20, entity.PostalCode);
            command.AddNullableStringParameter("@Gstin", 20, entity.Gstin);
            command.Parameters.Add("@CurrencySymbol", SqlDbType.NVarChar, 10).Value =
                NormalizeCurrencySymbol(entity.CurrencySymbol);
            command.AddDecimalParameter("@DefaultTaxRate", entity.DefaultTaxRate, 5, 2);
        }

        private static string NormalizeCurrencySymbol(string value)
        {
            string trimmed = (value ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(trimmed) ||
                trimmed == "?" ||
                trimmed == "??" ||
                trimmed == "â‚¹" ||
                string.Equals(trimmed, "&#8377;", System.StringComparison.OrdinalIgnoreCase) ||
                string.Equals(trimmed, "&#x20B9;", System.StringComparison.OrdinalIgnoreCase))
            {
                return "₹";
            }

            return trimmed;
        }

        public void AddUpdateParameters(SqlCommand command, StoreSettings entity)
        {
            AddInsertParameters(command, entity);
            command.Parameters.Add("@SettingId", SqlDbType.Int).Value = entity.SettingId;
        }
    }

    public sealed class SettingsRepository : GenericRepository<StoreSettings>
    {
        public SettingsRepository() : base(new SettingsSqlEntityMapper()) { }
        public SettingsRepository(DatabaseService db) : base(db, new SettingsSqlEntityMapper()) { }

        public StoreSettings GetCurrentSettings()
        {
            return Db.ExecuteSingle(
                @"SELECT TOP (1) SettingId, BusinessName, BusinessPhone, BusinessEmail, Address, City, State,
                         PostalCode, Gstin, CurrencySymbol, DefaultTaxRate, UpdatedAt
                  FROM dbo.Settings
                  ORDER BY SettingId;",
                Mapper.Map,
                operationName: "SettingsRepository.GetCurrentSettings");
        }

        public int SaveSettings(StoreSettings settings)
        {
            if (settings == null) throw new ArgumentNullException("settings");

            return Db.ExecuteInTransaction((conn, tx) =>
            {
                StoreSettings existing = Db.ExecuteSingle(
                    @"SELECT TOP (1) SettingId, BusinessName, BusinessPhone, BusinessEmail, Address, City, State,
                             PostalCode, Gstin, CurrencySymbol, DefaultTaxRate, UpdatedAt
                      FROM dbo.Settings ORDER BY SettingId;",
                    Mapper.Map,
                    existingConnection: conn,
                    existingTransaction: tx,
                    operationName: "SettingsRepository.SaveSettings.Lookup");

                if (existing == null)
                {
                    return base.Add(settings, conn, tx);
                }

                settings.SettingId = existing.SettingId;
                if (string.IsNullOrWhiteSpace(settings.City)) settings.City = existing.City;
                if (string.IsNullOrWhiteSpace(settings.State)) settings.State = existing.State;
                if (string.IsNullOrWhiteSpace(settings.PostalCode)) settings.PostalCode = existing.PostalCode;
                if (string.IsNullOrWhiteSpace(settings.Gstin)) settings.Gstin = existing.Gstin;
                if (string.IsNullOrWhiteSpace(settings.CurrencySymbol)) settings.CurrencySymbol = existing.CurrencySymbol;
                if (settings.DefaultTaxRate <= 0) settings.DefaultTaxRate = existing.DefaultTaxRate;

                base.Update(settings, conn, tx);
                return existing.SettingId;
            }, "SettingsRepository.SaveSettings");
        }
    }
}
