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

    public class AIGWLLMModelPrice : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Model unit price UUID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelPriceId")]
        public string ModelPriceId{ get; set; }

        /// <summary>
        /// <p>Model provider name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderName")]
        public string ProviderName{ get; set; }

        /// <summary>
        /// <p>Custom model provider name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomProviderName")]
        public string CustomProviderName{ get; set; }

        /// <summary>
        /// <p>Bound custom provider ID. This parameter is not returned if no provider is bound.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomProviderId")]
        public string CustomProviderId{ get; set; }

        /// <summary>
        /// <p>Model name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>Currency unit of the model unit price.</p><p>Valid values:</p><ul><li>CNY: Chinese Yuan</li></ul><p>Currently, only CNY is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Currency")]
        public string Currency{ get; set; }

        /// <summary>
        /// <p>Model input unit price.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputPrice")]
        public string InputPrice{ get; set; }

        /// <summary>
        /// <p>Model output unit price.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputPrice")]
        public string OutputPrice{ get; set; }

        /// <summary>
        /// <p>Supported pricing units include Per1KTokens, Per1MTokens, PerSecond, PerMinute, Per1KCharacters, Per10KCharacters, PerImage, PerRequest, and PerCredit. All billable items in the new format share one unit from the PriceUnits catalog.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceUnit")]
        public string PriceUnit{ get; set; }

        /// <summary>
        /// <p>Supported unit price types include Fixed, Tiered, and TimeBased. Multimodal pricing uses Fixed.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceType")]
        public string PriceType{ get; set; }

        /// <summary>
        /// <p>Model cache hit input unit price.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachedInputPrice")]
        public string CachedInputPrice{ get; set; }

        /// <summary>
        /// <p>Creation time of the model unit price configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Update time of the model unit price configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>Model tiered price configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tiers")]
        public AIGWLLMModelPriceTier[] Tiers{ get; set; }

        /// <summary>
        /// <p>Official current price status.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OfficialPriceStatus")]
        public AIGWOfficialModelPriceItem OfficialPriceStatus{ get; set; }

        /// <summary>
        /// <p>Additional parameters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtParams")]
        public KeyValue[] ExtParams{ get; set; }

        /// <summary>
        /// <p>Model provider.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>Time-based unit price configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimePeriods")]
        public AIGWModelPriceTimePeriodItem[] TimePeriods{ get; set; }

        /// <summary>
        /// <p>Default price used when time-based billing does not hit any time period.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultPrice")]
        public AIGWModelPriceDefaultPrice DefaultPrice{ get; set; }

        /// <summary>
        /// <p>Model billing scenarios include Chat, Embedding, Rerank, Video, ASR, TTS, and Image.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneType")]
        public string SceneType{ get; set; }

        /// <summary>
        /// <p>ID of the billing catalog bound to the model unit price.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogId")]
        public string CatalogId{ get; set; }

        /// <summary>
        /// <p>Billing catalog version bound to the model unit price.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogVersion")]
        public ulong? CatalogVersion{ get; set; }

        /// <summary>
        /// <p>Configured billable items and unit prices. All billable items share the same PriceUnit.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceItems")]
        public AIGWLLMModelPriceBillingItem[] PriceItems{ get; set; }

        /// <summary>
        /// <p>Provider ID. The bound custom provider ID is returned first. If no custom provider ID is bound, the catalog ID is returned. This parameter is omitted if no catalog ID is found.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderId")]
        public string ProviderId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelPriceId", this.ModelPriceId);
            this.SetParamSimple(map, prefix + "ProviderName", this.ProviderName);
            this.SetParamSimple(map, prefix + "CustomProviderName", this.CustomProviderName);
            this.SetParamSimple(map, prefix + "CustomProviderId", this.CustomProviderId);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "Currency", this.Currency);
            this.SetParamSimple(map, prefix + "InputPrice", this.InputPrice);
            this.SetParamSimple(map, prefix + "OutputPrice", this.OutputPrice);
            this.SetParamSimple(map, prefix + "PriceUnit", this.PriceUnit);
            this.SetParamSimple(map, prefix + "PriceType", this.PriceType);
            this.SetParamSimple(map, prefix + "CachedInputPrice", this.CachedInputPrice);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamArrayObj(map, prefix + "Tiers.", this.Tiers);
            this.SetParamObj(map, prefix + "OfficialPriceStatus.", this.OfficialPriceStatus);
            this.SetParamArrayObj(map, prefix + "ExtParams.", this.ExtParams);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamArrayObj(map, prefix + "TimePeriods.", this.TimePeriods);
            this.SetParamObj(map, prefix + "DefaultPrice.", this.DefaultPrice);
            this.SetParamSimple(map, prefix + "SceneType", this.SceneType);
            this.SetParamSimple(map, prefix + "CatalogId", this.CatalogId);
            this.SetParamSimple(map, prefix + "CatalogVersion", this.CatalogVersion);
            this.SetParamArrayObj(map, prefix + "PriceItems.", this.PriceItems);
            this.SetParamSimple(map, prefix + "ProviderId", this.ProviderId);
        }
    }
}

