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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class Model : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Model name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>Model ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelId")]
        public string ModelId{ get; set; }

        /// <summary>
        /// <p>Model id alias list</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraModelIds")]
        public string[] ExtraModelIds{ get; set; }

        /// <summary>
        /// <p>Model display name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// <p>Model description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Model overview.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Summary")]
        public string Summary{ get; set; }

        /// <summary>
        /// <p>Model type. Parameter values: Text, Vision, Multimodal, Speech, Embedding.</p><p>Enumeration values:</p><ul><li>Text: language model</li><li>Vision: vision model</li><li>Multimodal: multimodal model</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelType")]
        public string ModelType{ get; set; }

        /// <summary>
        /// <p>Model brand.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Brand")]
        public string Brand{ get; set; }

        /// <summary>
        /// <p>Model icon.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelImage")]
        public ModelImage ModelImage{ get; set; }

        /// <summary>
        /// <p>Model provider.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>Model provider details of markdown native content</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderIntroduction")]
        public string ProviderIntroduction{ get; set; }

        /// <summary>
        /// <p>Model status. Value: online, offline.</p><p>Enumeration values:</p><ul><li>online: online</li><li>pre-offline: pre-offline</li><li>discontinued: stop new purchases</li><li>maintenance: maintaining</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Tag list.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string[] Tags{ get; set; }

        /// <summary>
        /// <p>Billing information list.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelChargingInfo")]
        public ModelChargingInfo[] ModelChargingInfo{ get; set; }

        /// <summary>
        /// <p>Model specification.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelSpec")]
        public ModelSpec ModelSpec{ get; set; }

        /// <summary>
        /// <p>Release time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReleaseAt")]
        public string ReleaseAt{ get; set; }

        /// <summary>
        /// <p>Recommended sequence. A smaller value indicates a higher position.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecommendWeight")]
        public long? RecommendWeight{ get; set; }

        /// <summary>
        /// <p>Model access information, including the availability configuration of the model in each site and region. If empty, it means no regional information is configured and the model is unavailable.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelAccessInfo")]
        public ModelAccessInfo ModelAccessInfo{ get; set; }

        /// <summary>
        /// <p>Trial package information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FreeTrialInfo")]
        public ModelFreeTrialInfo FreeTrialInfo{ get; set; }

        /// <summary>
        /// <p>Model decommissioning time. When Status=pre-offline, the model decommissioning time will be configured.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfflineAt")]
        public string OfflineAt{ get; set; }

        /// <summary>
        /// <p>Cessation of purchase time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiscontinuedAt")]
        public string DiscontinuedAt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "ModelId", this.ModelId);
            this.SetParamArraySimple(map, prefix + "ExtraModelIds.", this.ExtraModelIds);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Summary", this.Summary);
            this.SetParamSimple(map, prefix + "ModelType", this.ModelType);
            this.SetParamSimple(map, prefix + "Brand", this.Brand);
            this.SetParamObj(map, prefix + "ModelImage.", this.ModelImage);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "ProviderIntroduction", this.ProviderIntroduction);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArraySimple(map, prefix + "Tags.", this.Tags);
            this.SetParamArrayObj(map, prefix + "ModelChargingInfo.", this.ModelChargingInfo);
            this.SetParamObj(map, prefix + "ModelSpec.", this.ModelSpec);
            this.SetParamSimple(map, prefix + "ReleaseAt", this.ReleaseAt);
            this.SetParamSimple(map, prefix + "RecommendWeight", this.RecommendWeight);
            this.SetParamObj(map, prefix + "ModelAccessInfo.", this.ModelAccessInfo);
            this.SetParamObj(map, prefix + "FreeTrialInfo.", this.FreeTrialInfo);
            this.SetParamSimple(map, prefix + "OfflineAt", this.OfflineAt);
            this.SetParamSimple(map, prefix + "DiscontinuedAt", this.DiscontinuedAt);
        }
    }
}

