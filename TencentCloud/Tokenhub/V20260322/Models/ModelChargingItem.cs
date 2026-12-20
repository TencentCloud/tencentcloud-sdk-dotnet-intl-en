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

    public class ModelChargingItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Price dimension flag. Values: Input, Output, Cache, Thinking, BatchInput, BatchOutput, BatchCache, ImageInput, ImageOutput, Search.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceName")]
        public string PriceName{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// <p>Price value.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Price")]
        public string Price{ get; set; }

        /// <summary>
        /// <p>Price unit. The backend directly provides text in the current language (for example, CNY/million tokens, CNY/image, points/time).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceUnit")]
        public string PriceUnit{ get; set; }

        /// <summary>
        /// <p>Peak price. Being empty indicates no peak pricing</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeakPrice")]
        public string PeakPrice{ get; set; }

        /// <summary>
        /// <p>Specifications description. For example, vision/speech models have values (such as with reference video 540P, image-to-video first frame 720P, action control 1080P, audio - unspecified timbre). Other models are empty.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Specification")]
        public string Specification{ get; set; }

        /// <summary>
        /// <p>Token amount description. For example, vision/speech models have a value (such as 62,500 Tokens for the first second, and 15,625 Tokens per second subsequently), while other models are empty.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Usage")]
        public string Usage{ get; set; }

        /// <summary>
        /// <p>Reference/estimated charge description. For example, vision/speech models have values (such as 0.625 CNY for the first second, 0.15625 CNY for each subsequent second). Other models are empty.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReferencePrice")]
        public string ReferencePrice{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PriceName", this.PriceName);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "Price", this.Price);
            this.SetParamSimple(map, prefix + "PriceUnit", this.PriceUnit);
            this.SetParamSimple(map, prefix + "PeakPrice", this.PeakPrice);
            this.SetParamSimple(map, prefix + "Specification", this.Specification);
            this.SetParamSimple(map, prefix + "Usage", this.Usage);
            this.SetParamSimple(map, prefix + "ReferencePrice", this.ReferencePrice);
        }
    }
}

