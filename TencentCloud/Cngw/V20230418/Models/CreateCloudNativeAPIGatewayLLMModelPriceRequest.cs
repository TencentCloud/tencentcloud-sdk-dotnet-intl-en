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

    public class CreateCloudNativeAPIGatewayLLMModelPriceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Gateway instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>Type of the model provider.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>Model name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>Supported unit price types include Fixed, Tiered, and TimeBased. Multimodal pricing supports only Fixed.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceType")]
        public string PriceType{ get; set; }

        /// <summary>
        /// <p>Supported pricing units include Per1KTokens, Per1MTokens, PerSecond, PerMinute, Per1KCharacters, Per10KCharacters, PerImage, PerRequest, and PerCredit. All billable items in the new format share one unit from the PriceUnits catalog.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceUnit")]
        public string PriceUnit{ get; set; }

        /// <summary>
        /// <p>Currency type of the model unit price.</p><p>Valid values:</p><ul><li>CNY: Chinese Yuan</li></ul><p>Currently, only CNY is supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Currency")]
        public string Currency{ get; set; }

        /// <summary>
        /// <p>Custom provider name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomProviderName")]
        public string CustomProviderName{ get; set; }

        /// <summary>
        /// <p>Custom provider ID. Only IDs with the provider- prefix are bound. If this parameter is not passed or is an empty string, no binding is performed. Other values are ignored and are neither stored nor delivered.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomProviderId")]
        public string CustomProviderId{ get; set; }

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
        /// <p>Cache hit model input unit price.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachedInputPrice")]
        public string CachedInputPrice{ get; set; }

        /// <summary>
        /// <p>Model tiered price.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tiers")]
        public AIGWLLMModelPriceTier[] Tiers{ get; set; }

        /// <summary>
        /// <p>Time-based pricing configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimePeriods")]
        public AIGWModelPriceTimePeriodItem[] TimePeriods{ get; set; }

        /// <summary>
        /// <p>Default unit price when time-based billing does not hit any time period.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultPrice")]
        public AIGWModelPriceDefaultPrice DefaultPrice{ get; set; }

        /// <summary>
        /// <p>Additional parameters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtParams")]
        public KeyValue[] ExtParams{ get; set; }

        /// <summary>
        /// <p>Model scenarios support Chat, Embedding, Rerank, Video, ASR, TTS, and Image. For multimodal creation, use the scenarios returned by the directory.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneType")]
        public string SceneType{ get; set; }

        /// <summary>
        /// <p>Stable ID returned by the catalog API. The new ID is a 32-bit UUID without hyphens and is compatible with historical IDs, with a maximum length of 64 characters. Required for multimodal creation.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogId")]
        public string CatalogId{ get; set; }

        /// <summary>
        /// <p>Catalog version being enabled. Required for multimodal creation.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogVersion")]
        public ulong? CatalogVersion{ get; set; }

        /// <summary>
        /// <p>For multimodal creation, enter 1 to 256 catalog billable items and unit prices, with a maximum of 65535 bytes after serialization.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceItems")]
        public AIGWLLMModelPriceBillingItem[] PriceItems{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "PriceType", this.PriceType);
            this.SetParamSimple(map, prefix + "PriceUnit", this.PriceUnit);
            this.SetParamSimple(map, prefix + "Currency", this.Currency);
            this.SetParamSimple(map, prefix + "CustomProviderName", this.CustomProviderName);
            this.SetParamSimple(map, prefix + "CustomProviderId", this.CustomProviderId);
            this.SetParamSimple(map, prefix + "InputPrice", this.InputPrice);
            this.SetParamSimple(map, prefix + "OutputPrice", this.OutputPrice);
            this.SetParamSimple(map, prefix + "CachedInputPrice", this.CachedInputPrice);
            this.SetParamArrayObj(map, prefix + "Tiers.", this.Tiers);
            this.SetParamArrayObj(map, prefix + "TimePeriods.", this.TimePeriods);
            this.SetParamObj(map, prefix + "DefaultPrice.", this.DefaultPrice);
            this.SetParamArrayObj(map, prefix + "ExtParams.", this.ExtParams);
            this.SetParamSimple(map, prefix + "SceneType", this.SceneType);
            this.SetParamSimple(map, prefix + "CatalogId", this.CatalogId);
            this.SetParamSimple(map, prefix + "CatalogVersion", this.CatalogVersion);
            this.SetParamArrayObj(map, prefix + "PriceItems.", this.PriceItems);
        }
    }
}

