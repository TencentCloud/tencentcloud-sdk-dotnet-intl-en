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

    public class UpdateSchemaRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Data catalog name. Required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogName")]
        public string CatalogName{ get; set; }

        /// <summary>
        /// <p>schema name. Required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchemaName")]
        public string SchemaName{ get; set; }

        /// <summary>
        /// <p>Unique id of the workspace where the call is made. Required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// <p>New description. Optional. If empty, the comment is not modified.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewComment")]
        public string NewComment{ get; set; }

        /// <summary>
        /// <p>Data source connection ID. Optional. The analytics edition catalog does not support write operations. If a non-empty value is passed, an error is returned. You can obtain the ID through ListConnections.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionId")]
        public string ConnectionId{ get; set; }

        /// <summary>
        /// <p>Data catalog source. Optional (new field added for Setats fusion). Valid values: METALAKE (pro edition tclake) / CONNECTION (analytics edition Linked Catalog) / SETATS (Setats metadata). Routing priority: Explicit non-empty CatalogSource &gt; Non-empty ConnectionId (treated as CONNECTION) &gt; Default METALAKE. If CatalogSource is not empty, ConnectionId is ignored.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CatalogName", this.CatalogName);
            this.SetParamSimple(map, prefix + "SchemaName", this.SchemaName);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "NewComment", this.NewComment);
            this.SetParamSimple(map, prefix + "ConnectionId", this.ConnectionId);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
        }
    }
}

