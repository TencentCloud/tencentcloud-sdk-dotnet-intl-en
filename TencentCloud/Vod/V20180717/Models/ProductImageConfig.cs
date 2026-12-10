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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class ProductImageConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Prompt for generating the image background. If this field is default, inspiration is generated automatically.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompt")]
        public string Prompt{ get; set; }

        /// <summary>
        /// Prompt used to prevent the model from image generation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NegativePrompt")]
        public string NegativePrompt{ get; set; }

        /// <summary>
        /// A detailed product description helps generate images that better meet requirements.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductDesc")]
        public string ProductDesc{ get; set; }

        /// <summary>
        /// Special requirements. If any, input them through this field.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MoreRequirement")]
        public string MoreRequirement{ get; set; }

        /// <summary>
        /// Number of images expected to be generated. Default value: 1. Maximum valid value: 10.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputImageCount")]
        public ulong? OutputImageCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Prompt", this.Prompt);
            this.SetParamSimple(map, prefix + "NegativePrompt", this.NegativePrompt);
            this.SetParamSimple(map, prefix + "ProductDesc", this.ProductDesc);
            this.SetParamSimple(map, prefix + "MoreRequirement", this.MoreRequirement);
            this.SetParamSimple(map, prefix + "OutputImageCount", this.OutputImageCount);
        }
    }
}

