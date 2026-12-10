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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class TaskDataRegistry : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Data source ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceId")]
        public string DatasourceId{ get; set; }

        /// <summary>
        /// Database name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseName")]
        public string DatabaseName{ get; set; }

        /// <summary>
        /// Table name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }

        /// <summary>
        /// Partition name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionName")]
        public string PartitionName{ get; set; }

        /// <summary>
        /// Input output table data type.
        /// Input stream:
        ///  UPSTREAM,
        /// Output stream:
        ///   DOWNSTREAM;.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataFlowType")]
        public string DataFlowType{ get; set; }

        /// <summary>
        /// Physical unique ID..
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TablePhysicalId")]
        public string TablePhysicalId{ get; set; }

        /// <summary>
        /// Database unique id..
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbGuid")]
        public string DbGuid{ get; set; }

        /// <summary>
        /// Unique id of the table.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableGuid")]
        public string TableGuid{ get; set; }

        /// <summary>
        /// Catalog name
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogName")]
        public string CatalogName{ get; set; }

        /// <summary>
        /// Data source name
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceName")]
        public string DatasourceName{ get; set; }

        /// <summary>
        /// Catalog (if any).Database (if any).Table name
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QualifiedName")]
        public string QualifiedName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatasourceId", this.DatasourceId);
            this.SetParamSimple(map, prefix + "DatabaseName", this.DatabaseName);
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
            this.SetParamSimple(map, prefix + "PartitionName", this.PartitionName);
            this.SetParamSimple(map, prefix + "DataFlowType", this.DataFlowType);
            this.SetParamSimple(map, prefix + "TablePhysicalId", this.TablePhysicalId);
            this.SetParamSimple(map, prefix + "DbGuid", this.DbGuid);
            this.SetParamSimple(map, prefix + "TableGuid", this.TableGuid);
            this.SetParamSimple(map, prefix + "CatalogName", this.CatalogName);
            this.SetParamSimple(map, prefix + "DatasourceName", this.DatasourceName);
            this.SetParamSimple(map, prefix + "QualifiedName", this.QualifiedName);
        }
    }
}

