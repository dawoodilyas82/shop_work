using Inventory_Management_System.Utilities;
using MySql.Data.MySqlClient;
using System.Data;

namespace Inventory_Management_System
{
    public static class InventoryModel
    {
        private static string genericDataFetchQuery = $@"SELECT 
                                                        {DBConstants.CODE} as {LabelConstants.FILTER_CODE}, 
                                                        {DBConstants.DESCRIPTION} as {LabelConstants.DESCRIPTION},
                                                        {DBConstants.QUANTITY} as {LabelConstants.QUANTITY},
                                                        {DBConstants.RATE_PER_PIECE} as {LabelConstants.RATE_PER_PIECE},
                                                        {DBConstants.ITEMS_PER_BOX} as {LabelConstants.ITEMS_PER_BOX},
                                                        {DBConstants.Company} as {LabelConstants.Company} 
                                                        FROM {DBConstants.ITEMS_TABLE}";

        public static DataTable getDataForCode(string code)
        {
            return DatabaseUtil.fetchDataQuery(
                $@"{genericDataFetchQuery} where {DBConstants.CODE} = @code",
                new MySqlParameter("@code", code));
        }
        public static DataTable getDataByCode(string code)
        {
            return DatabaseUtil.fetchDataQuery(
                $@"{genericDataFetchQuery} where {DBConstants.CODE} like @code",
                new MySqlParameter("@code", $"{code}%"));
        }
        public static DataTable getDataByDesc(string desc)
        {
            return DatabaseUtil.fetchDataQuery(
                $@"{genericDataFetchQuery} where {DBConstants.DESCRIPTION} like @description",
                new MySqlParameter("@description", $"%{desc}%"));
        }
        public static DataTable getDataByCompany(string company)
        {
            return DatabaseUtil.fetchDataQuery(
                $@"{genericDataFetchQuery} where {DBConstants.Company} like @company",
                new MySqlParameter("@company", $"{company}%"));
        }

        public static DataTable getAllData()
        {
            return DatabaseUtil.fetchDataQuery(genericDataFetchQuery);
        }
        public static bool insertData(string code, string des, string rate_pp, string items_per_box, string quan, string company)
        {
            if (!doesRecordExist(code)){
                return DatabaseUtil.CommandExecutionQuery(
                    $@"INSERT into {DBConstants.ITEMS_TABLE}({DBConstants.CODE},{DBConstants.DESCRIPTION},{DBConstants.RATE_PER_PIECE},{DBConstants.ITEMS_PER_BOX},{DBConstants.Company},{DBConstants.QUANTITY}) 
                    values(@code,@description,@ratePerPiece,@itemsPerBox,@company,@quantity)",
                    new MySqlParameter("@code", code),
                    new MySqlParameter("@description", des),
                    new MySqlParameter("@ratePerPiece", rate_pp),
                    new MySqlParameter("@itemsPerBox", items_per_box),
                    new MySqlParameter("@company", company),
                    new MySqlParameter("@quantity", quan));
            }
            return false;
        }
        public static bool deleteData(string code)
        {
            return DatabaseUtil.CommandExecutionQuery(
                $@"DELETE FROM {DBConstants.ITEMS_TABLE} WHERE {DBConstants.CODE} = @code",
                new MySqlParameter("@code", code));
        }
        public static bool doesRecordExist(string code)
        {
            return DatabaseUtil.doesRecordExistAgainstQuery(
                $@"SELECT 1 FROM {DBConstants.ITEMS_TABLE} WHERE {DBConstants.CODE}=@code",
                new MySqlParameter("@code", code));
        }
        public static bool isLoggedIn(string username, string password)
        {
            return DatabaseUtil.doesRecordExistAgainstQuery(
                "SELECT 1 FROM user_info where name=@username AND password=@password",
                new MySqlParameter("@username", username),
                new MySqlParameter("@password", password));
        }
        public static bool updateData(string code, string des, string rate_pp, string items_per_box, string quan, string company)
        {
            return DatabaseUtil.CommandExecutionQuery(
                $@"UPDATE {DBConstants.ITEMS_TABLE}
                SET {DBConstants.DESCRIPTION}=@description,
                    {DBConstants.RATE_PER_PIECE}=@ratePerPiece,
                    {DBConstants.ITEMS_PER_BOX}=@itemsPerBox,
                    {DBConstants.Company}=@company,
                    {DBConstants.QUANTITY}=@quantity
                WHERE {DBConstants.CODE}=@code",
                new MySqlParameter("@description", des),
                new MySqlParameter("@ratePerPiece", rate_pp),
                new MySqlParameter("@itemsPerBox", items_per_box),
                new MySqlParameter("@company", company),
                new MySqlParameter("@quantity", quan),
                new MySqlParameter("@code", code));
        }
    }
}
