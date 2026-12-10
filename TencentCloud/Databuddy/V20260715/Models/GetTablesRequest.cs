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

    public class GetTablesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique id of the workspace where the API is called. This parameter is required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>List of full table names in the format of catalogName.schemaName.tableName. This parameter is required. At least 1 and at most 20 entries are allowed.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FullNames")]
        public string[] FullNames{ get; set; }

        /// <summary>
        /// <p>Data retrieval option. This parameter is optional. It controls whether to return permission information and whether to filter by permission.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FetchOption")]
        public FetchOption FetchOption{ get; set; }

        /// <summary>
        /// Data source connection ID. This parameter is optional (a new field in the integrated edition). If it is not empty, the analysis edition path is used, and all FullNames must belong to the same catalog (an additional constraint of the analysis edition). If it is empty/not specified, the professional edition TcLake path is used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionId")]
        public string ConnectionId{ get; set; }

        /// <summary>
        /// Data catalog source. This parameter is optional (a new field in the Setats integrated edition). Valid values: METALAKE (professional edition tclake), CONNECTION (analysis edition Linked Catalog), and SETATS (Setats metadata). Routing priority: Explicitly non-empty CatalogSource > non-empty ConnectionId (treated as CONNECTION) > default METALAKE. If CatalogSource is not empty, ConnectionId will be ignored.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamArraySimple(map, prefix + "FullNames.", this.FullNames);
            this.SetParamObj(map, prefix + "FetchOption.", this.FetchOption);
            this.SetParamSimple(map, prefix + "ConnectionId", this.ConnectionId);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
        }
    }
}

