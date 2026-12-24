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

    public class AIGWLLMModelBillingCatalog : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Stable catalog ID. The new ID is a 32-bit UUID without hyphens, which is used by the client as the return value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogId")]
        public string CatalogId{ get; set; }

        /// <summary>
        /// Catalog version. Submit it as-is when saving the unit price.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogVersion")]
        public ulong? CatalogVersion{ get; set; }

        /// <summary>
        /// Vendor type identifier.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// Model ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// Display name of the model in the catalog.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// Non-chat scenarios: Embedding / Rerank / Video / ASR / TTS / Image.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneType")]
        public string SceneType{ get; set; }

        /// <summary>
        /// Optional array of pricing units. It must be non-empty and contain no duplicate units, and only include adapted units of the same dimension. When creating a unit price, select one PriceUnit to submit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceUnits")]
        public string[] PriceUnits{ get; set; }

        /// <summary>
        /// Operation display information. It is not used for billing selection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportedOperations")]
        public string[] SupportedOperations{ get; set; }

        /// <summary>
        /// Fixed billable item definition. Unit, Metric, or Conditions are not returned.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceItemDefinitions")]
        public AIGWLLMModelBillingItemDefinition[] PriceItemDefinitions{ get; set; }

        /// <summary>
        /// Minimum gateway version. For multimodal pricing in this release, the minimum version is 3.9.9.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinGatewayVersion")]
        public string MinGatewayVersion{ get; set; }

        /// <summary>
        /// Indicates whether the catalog is available. Currently, only available items are returned.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Available")]
        public bool? Available{ get; set; }

        /// <summary>
        /// Reason why the catalog is unavailable. Currently, unavailable catalogs are filtered out, so this field is usually omitted.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnavailableReason")]
        public string UnavailableReason{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CatalogId", this.CatalogId);
            this.SetParamSimple(map, prefix + "CatalogVersion", this.CatalogVersion);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "SceneType", this.SceneType);
            this.SetParamArraySimple(map, prefix + "PriceUnits.", this.PriceUnits);
            this.SetParamArraySimple(map, prefix + "SupportedOperations.", this.SupportedOperations);
            this.SetParamArrayObj(map, prefix + "PriceItemDefinitions.", this.PriceItemDefinitions);
            this.SetParamSimple(map, prefix + "MinGatewayVersion", this.MinGatewayVersion);
            this.SetParamSimple(map, prefix + "Available", this.Available);
            this.SetParamSimple(map, prefix + "UnavailableReason", this.UnavailableReason);
        }
    }
}

