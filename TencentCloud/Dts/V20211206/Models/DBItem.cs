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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class DBItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Name of the database to be migrated or synced, which is required if `ObjectMode` is `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbName")]
        public string DbName{ get; set; }

        /// <summary>
        /// Name of the database after migration or sync, which is the same as the source database name by default.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewDbName")]
        public string NewDbName{ get; set; }

        /// <summary>
        /// The schema to be migrated or synced
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchemaName")]
        public string SchemaName{ get; set; }

        /// <summary>
        /// Name of the schema after migration or sync
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewSchemaName")]
        public string NewSchemaName{ get; set; }

        /// <summary>
        /// Database selection mode, which is required if `ObjectMode` is `partial`. Valid values: `all`, `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBMode")]
        public string DBMode{ get; set; }

        /// <summary>
        /// Schema selection mode. Valid values: `all`, `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchemaMode")]
        public string SchemaMode{ get; set; }

        /// <summary>
        /// Table selection mode, which is required if `DBMode` is `partial`. Valid values: `all`, `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableMode")]
        public string TableMode{ get; set; }

        /// <summary>
        /// The set of table objects, which is required if `TableMode` is `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tables")]
        public TableItem[] Tables{ get; set; }

        /// <summary>
        /// View selection mode. Valid values: `all`, `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ViewMode")]
        public string ViewMode{ get; set; }

        /// <summary>
        /// The set of view objects, which is required if `ViewMode` is `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Views")]
        public ViewItem[] Views{ get; set; }

        /// <summary>
        /// Role selection mode, which is exclusive to PostgreSQL. Valid values: `all`, `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleMode")]
        public string RoleMode{ get; set; }

        /// <summary>
        /// Role, which is exclusive to PostgreSQL and required if `RoleMode` is `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Roles")]
        public RoleItem[] Roles{ get; set; }

        /// <summary>
        /// Sync mode. Valid values: `partial`, `all`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionMode")]
        public string FunctionMode{ get; set; }

        /// <summary>
        /// Sync mode. Valid values: `partial`, `all`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerMode")]
        public string TriggerMode{ get; set; }

        /// <summary>
        /// Sync mode. Valid values: `partial`, `all`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventMode")]
        public string EventMode{ get; set; }

        /// <summary>
        /// Sync mode. Valid values: `partial`, `all`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcedureMode")]
        public string ProcedureMode{ get; set; }

        /// <summary>
        /// This parameter is required if `FunctionMode` is `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Functions")]
        public string[] Functions{ get; set; }

        /// <summary>
        /// This parameter is required if `ProcedureMode` is `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Procedures")]
        public string[] Procedures{ get; set; }

        /// <summary>
        /// This parameter is required if `EventMode` is `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Events")]
        public string[] Events{ get; set; }

        /// <summary>
        /// This parameter is required if `TriggerMode` is `partial`.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Triggers")]
        public string[] Triggers{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DbName", this.DbName);
            this.SetParamSimple(map, prefix + "NewDbName", this.NewDbName);
            this.SetParamSimple(map, prefix + "SchemaName", this.SchemaName);
            this.SetParamSimple(map, prefix + "NewSchemaName", this.NewSchemaName);
            this.SetParamSimple(map, prefix + "DBMode", this.DBMode);
            this.SetParamSimple(map, prefix + "SchemaMode", this.SchemaMode);
            this.SetParamSimple(map, prefix + "TableMode", this.TableMode);
            this.SetParamArrayObj(map, prefix + "Tables.", this.Tables);
            this.SetParamSimple(map, prefix + "ViewMode", this.ViewMode);
            this.SetParamArrayObj(map, prefix + "Views.", this.Views);
            this.SetParamSimple(map, prefix + "RoleMode", this.RoleMode);
            this.SetParamArrayObj(map, prefix + "Roles.", this.Roles);
            this.SetParamSimple(map, prefix + "FunctionMode", this.FunctionMode);
            this.SetParamSimple(map, prefix + "TriggerMode", this.TriggerMode);
            this.SetParamSimple(map, prefix + "EventMode", this.EventMode);
            this.SetParamSimple(map, prefix + "ProcedureMode", this.ProcedureMode);
            this.SetParamArraySimple(map, prefix + "Functions.", this.Functions);
            this.SetParamArraySimple(map, prefix + "Procedures.", this.Procedures);
            this.SetParamArraySimple(map, prefix + "Events.", this.Events);
            this.SetParamArraySimple(map, prefix + "Triggers.", this.Triggers);
        }
    }
}

