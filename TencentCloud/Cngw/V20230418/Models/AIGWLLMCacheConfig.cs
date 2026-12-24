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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWLLMCacheConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Gateway instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>Resource type.</p><p>Enumeration values:</p><ul><li>ModelAPI: model API</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>Resource ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>Resource name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// <p>Whether to enable.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>Precise cache configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExactCache")]
        public AIGWExactCacheConfig ExactCache{ get; set; }

        /// <summary>
        /// <p>Semantic cache configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SemanticCache")]
        public AIGWSemanticCacheConfig SemanticCache{ get; set; }

        /// <summary>
        /// <p>Enable cache isolation.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableCacheIsolation")]
        public bool? EnableCacheIsolation{ get; set; }

        /// <summary>
        /// <p>Cache isolation dimension.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheIsolationDimension")]
        public string CacheIsolationDimension{ get; set; }

        /// <summary>
        /// <p>Cache only successful requests.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheOnlySuccess")]
        public bool? CacheOnlySuccess{ get; set; }

        /// <summary>
        /// <p>Cache header identifier.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheHeaderIndicator")]
        public bool? CacheHeaderIndicator{ get; set; }

        /// <summary>
        /// <p>List of cache types.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheTypes")]
        public string[] CacheTypes{ get; set; }

        /// <summary>
        /// <p>Creation time.</p><p>Format: yyyy-MM-dd HH-mm-ss.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Modification time.</p><p>Format: yyyy-MM-dd HH-mm-ss.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamObj(map, prefix + "ExactCache.", this.ExactCache);
            this.SetParamObj(map, prefix + "SemanticCache.", this.SemanticCache);
            this.SetParamSimple(map, prefix + "EnableCacheIsolation", this.EnableCacheIsolation);
            this.SetParamSimple(map, prefix + "CacheIsolationDimension", this.CacheIsolationDimension);
            this.SetParamSimple(map, prefix + "CacheOnlySuccess", this.CacheOnlySuccess);
            this.SetParamSimple(map, prefix + "CacheHeaderIndicator", this.CacheHeaderIndicator);
            this.SetParamArraySimple(map, prefix + "CacheTypes.", this.CacheTypes);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
        }
    }
}

