/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Ssm.V20190923.Models
{
    using System.Collections.Generic;

    public class ProductPrivilegeUnit : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Permission name. Currently supported options:
        /// GlobalPrivileges
        /// DatabasePrivileges
        /// TablePrivileges
        /// ColumnPrivileges
        /// 
        /// When the permission is DatabasePrivileges, the database name must be specified through the Database parameter;
        /// 
        /// When the permission is TablePrivileges, the database name and the table name in the database must be specified through the Database and TableName parameters;
        /// 
        /// When the permission is ColumnPrivileges, the database, the table name in the database, and the column name in the table must be specified through the Database, TableName, and CoulmnName parameters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivilegeName")]
        public string PrivilegeName{ get; set; }

        /// <summary>
        /// List of permissions.
        /// For Mysql, the optional permission values are:
        /// 
        /// 1. For GlobalPrivileges, the optional permission values are: "SELECT","INSERT","UPDATE","DELETE","CREATE", "PROCESS", "DROP","REFERENCES","INDEX","ALTER","SHOW DATABASES","CREATE TEMPORARY TABLES","LOCK TABLES","EXECUTE","CREATE VIEW","SHOW VIEW","CREATE ROUTINE","ALTER ROUTINE","EVENT","TRIGGER".
        /// Note: If this parameter is not passed, the permission will be cleared.
        /// 
        /// 2. For DatabasePrivileges, the optional permission values are: "SELECT","INSERT","UPDATE","DELETE","CREATE", "DROP","REFERENCES","INDEX","ALTER","CREATE TEMPORARY TABLES","LOCK TABLES","EXECUTE","CREATE VIEW","SHOW VIEW","CREATE ROUTINE","ALTER ROUTINE","EVENT","TRIGGER".
        /// Note: If this parameter is not passed, the permission will be cleared.
        /// 
        /// 3. For TablePrivileges, the optional permission values are: "SELECT","INSERT","UPDATE","DELETE","CREATE", "DROP","REFERENCES","INDEX","ALTER","CREATE VIEW","SHOW VIEW", "TRIGGER".
        /// Note: If this parameter is not passed, the permission will be cleared.
        /// 
        /// 4. For ColumnPrivileges, the optional permission values are: "SELECT","INSERT","UPDATE","REFERENCES".
        /// Note: If this parameter is not passed, the permission will be cleared.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Privileges")]
        public string[] Privileges{ get; set; }

        /// <summary>
        /// This value is valid only when PrivilegeName is DatabasePrivileges.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Database")]
        public string Database{ get; set; }

        /// <summary>
        /// This value is valid only when PrivilegeName is TablePrivileges, and in this case, Database must be filled in to explicitly specify the database instance.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }

        /// <summary>
        /// This value is valid only when PrivilegeName is ColumnPrivileges, and in this case, the following must be filled in:
        /// Database - explicitly specifies the database instance.
        /// TableName - explicitly specifies the table.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnName")]
        public string ColumnName{ get; set; }

        /// <summary>
        /// This value is valid only when PrivilegeName is SchemaPrivileges, and in this case, the following must be filled in:
        /// Currently required only for PostgreSQL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchemaName")]
        public string SchemaName{ get; set; }

        /// <summary>
        /// This value is valid only when PrivilegeName is SequencePrivileges, and in this case, the following must be filled in:
        /// Currently required only for PostgreSQL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SequenceName")]
        public string SequenceName{ get; set; }

        /// <summary>
        /// This value is valid only when PrivilegeName is ProcedurePrivileges, and in this case, the following must be filled in:
        /// Currently required only for PostgreSQL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcedureName")]
        public string ProcedureName{ get; set; }

        /// <summary>
        /// This value is valid only when PrivilegeName is TypePrivileges, and in this case, the following must be filled in:
        /// Currently required only for PostgreSQL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TypeName")]
        public string TypeName{ get; set; }

        /// <summary>
        /// This value is valid only when PrivilegeName is FunctionPrivileges, and in this case, the following must be filled in:
        /// Currently required only for PostgreSQL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionName")]
        public string FunctionName{ get; set; }

        /// <summary>
        /// This value is valid only when PrivilegeName is ViewPrivileges, and in this case, the following must be filled in:
        /// Currently required only for PostgreSQL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ViewName")]
        public string ViewName{ get; set; }

        /// <summary>
        /// This value is valid only when PrivilegeName is MatviewPrivileges, and in this case, the following must be filled in:
        /// Currently required only for PostgreSQL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatviewName")]
        public string MatviewName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PrivilegeName", this.PrivilegeName);
            this.SetParamArraySimple(map, prefix + "Privileges.", this.Privileges);
            this.SetParamSimple(map, prefix + "Database", this.Database);
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
            this.SetParamSimple(map, prefix + "ColumnName", this.ColumnName);
            this.SetParamSimple(map, prefix + "SchemaName", this.SchemaName);
            this.SetParamSimple(map, prefix + "SequenceName", this.SequenceName);
            this.SetParamSimple(map, prefix + "ProcedureName", this.ProcedureName);
            this.SetParamSimple(map, prefix + "TypeName", this.TypeName);
            this.SetParamSimple(map, prefix + "FunctionName", this.FunctionName);
            this.SetParamSimple(map, prefix + "ViewName", this.ViewName);
            this.SetParamSimple(map, prefix + "MatviewName", this.MatviewName);
        }
    }
}

