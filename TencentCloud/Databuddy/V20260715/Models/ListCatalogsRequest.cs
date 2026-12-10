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

    public class ListCatalogsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique workspace id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Maximum number of results.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxResults")]
        public long? MaxResults{ get; set; }

        /// <summary>
        /// <p>Pagination token.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageToken")]
        public string PageToken{ get; set; }

        /// <summary>
        /// <p>catalog type. Valid values: TABLE, MODEL, and VOLUME.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Types")]
        public string[] Types{ get; set; }

        /// <summary>
        /// <p>Indicates whether to return only the catalogs that the current workspace has permission to access. If false, catalogs that the current user has permission to manage are also returned.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentWorkspaceOnly")]
        public bool? CurrentWorkspaceOnly{ get; set; }

        /// <summary>
        /// <p>Data retrieval option. Optional. Controls whether to return permission information and filter by permission.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FetchOption")]
        public FetchOption FetchOption{ get; set; }

        /// <summary>
        /// Data catalog source filter (new field in the integrated edition). For valid values, see CatalogSourceEnum. Empty array or not specified: Only tclake is queried. ["METALAKE"]: Only tclake is queried. ["CONNECTION"]: Only the analytics edition ana_catalog is queried. ["METALAKE","CONNECTION"]: Results are merged and returned.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSources")]
        public string[] CatalogSources{ get; set; }

        /// <summary>
        /// Data source connection ID. Optional. If specified, only catalogs/databases under this data source are returned. If not specified, no filtering is performed and all data is returned.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionId")]
        public string ConnectionId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "MaxResults", this.MaxResults);
            this.SetParamSimple(map, prefix + "PageToken", this.PageToken);
            this.SetParamArraySimple(map, prefix + "Types.", this.Types);
            this.SetParamSimple(map, prefix + "CurrentWorkspaceOnly", this.CurrentWorkspaceOnly);
            this.SetParamObj(map, prefix + "FetchOption.", this.FetchOption);
            this.SetParamArraySimple(map, prefix + "CatalogSources.", this.CatalogSources);
            this.SetParamSimple(map, prefix + "ConnectionId", this.ConnectionId);
        }
    }
}

