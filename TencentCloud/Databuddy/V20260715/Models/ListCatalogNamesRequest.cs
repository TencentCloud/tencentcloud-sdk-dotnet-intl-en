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

    public class ListCatalogNamesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Unique workspace id. Required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>Maximum number of results. Optional. Default value: 10.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxResults")]
        public string MaxResults{ get; set; }

        /// <summary>
        /// <p>Pagination token (Base64-encoded, containing offset, snapshotId, and other information).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageToken")]
        public string PageToken{ get; set; }

        /// <summary>
        /// <p>catalog type. See CatalogType (currently supported: TABLE, MODEL, VOLUME). Optional. If not specified, all types are queried by default.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Types")]
        public string[] Types{ get; set; }

        /// <summary>
        /// <p>Data catalog source filter. See CatalogSourceEnum for valid values (METALAKE/CONNECTION/SETATS).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSources")]
        public string[] CatalogSources{ get; set; }

        /// <summary>
        /// Data source connection ID. Optional. If specified, only catalogs/databases under this data source are returned. If not specified, no filtering is applied and all data is returned.</p>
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
            this.SetParamArraySimple(map, prefix + "CatalogSources.", this.CatalogSources);
            this.SetParamSimple(map, prefix + "ConnectionId", this.ConnectionId);
        }
    }
}

