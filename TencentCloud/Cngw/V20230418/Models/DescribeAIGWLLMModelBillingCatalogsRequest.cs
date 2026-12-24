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

    public class DescribeAIGWLLMModelBillingCatalogsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Gateway instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>Provider type. The maximum length is 64 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>Up to 6 items: Embedding / Rerank / Video / ASR / TTS / Image.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneTypes")]
        public string[] SceneTypes{ get; set; }

        /// <summary>
        /// <p>Filters by catalog ID. The maximum length is 64 characters. The new ID is a 32-bit UUID without hyphens.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogId")]
        public string CatalogId{ get; set; }

        /// <summary>
        /// <p>Matches model ID and catalog model display name. The maximum length is 128 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// <p>Number of items per page. Default value: 20. Maximum value: 200.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>Pagination offset. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamArraySimple(map, prefix + "SceneTypes.", this.SceneTypes);
            this.SetParamSimple(map, prefix + "CatalogId", this.CatalogId);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
        }
    }
}

