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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class SourceVO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>Directory name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogName")]
        public string CatalogName{ get; set; }

        /// <summary>
        /// <p>Database name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseName")]
        public string DatabaseName{ get; set; }

        /// <summary>
        /// <p>Table name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }

        /// <summary>
        /// <p>Data source ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceId")]
        public string DatasourceId{ get; set; }

        /// <summary>
        /// <p>Table type. Direct connection (AccessType=1): Data source ConnectionType (MYSQL / DORIS / ...); Non-direct connection (AccessType=2): TCC / SETATS.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableType")]
        public string TableType{ get; set; }

        /// <summary>
        /// <p>Access type. Valid values: 1=DIRECT (direct connection to the data source); 2=PLATFORM (non-direct connection or platform access).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public long? AccessType{ get; set; }

        /// <summary>
        /// <p>Data source name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceName")]
        public string DatasourceName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "CatalogName", this.CatalogName);
            this.SetParamSimple(map, prefix + "DatabaseName", this.DatabaseName);
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
            this.SetParamSimple(map, prefix + "DatasourceId", this.DatasourceId);
            this.SetParamSimple(map, prefix + "TableType", this.TableType);
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamSimple(map, prefix + "DatasourceName", this.DatasourceName);
        }
    }
}

