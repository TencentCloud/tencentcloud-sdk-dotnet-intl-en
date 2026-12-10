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

    public class AnalysisSpaceResourceItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Resource type enumeration: TABLE=data table; SEMANTIC_MODEL=metric model; ENTITY=ontology entity; LOGICAL_VIEW=logical view. Other values return InvalidParameter.InvalidParameter.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>Stable unique identifier of the resource. For TABLE, it is the three-part full name in the format catalog.schema.table. For SEMANTIC_MODEL, it is the metric model ID string. For ENTITY, it is the entity name, for example, order_entity. For LOGICAL_VIEW, it is the int64 string form of the logical view ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>Data source id for directly connected TABLE type data. This field is empty for non-directly connected TABLE.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionId")]
        public string ConnectionId{ get; set; }

        /// <summary>
        /// <p>Indicates whether the data is external (federated/directly connected) - Table-specific.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsExternal")]
        public bool? IsExternal{ get; set; }

        /// <summary>
        /// <p>Data catalog source. METALAKE (professional edition tclake) / CONNECTION (analysis edition Linked Catalog) / SETATS (Setats metadata).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ConnectionId", this.ConnectionId);
            this.SetParamSimple(map, prefix + "IsExternal", this.IsExternal);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
        }
    }
}

