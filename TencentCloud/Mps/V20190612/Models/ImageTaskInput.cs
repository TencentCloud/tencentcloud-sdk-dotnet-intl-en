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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class ImageTaskInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Image encoding configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncodeConfig")]
        public ImageEncodeConfig EncodeConfig{ get; set; }

        /// <summary>
        /// <p>Image enhancement configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnhanceConfig")]
        public ImageEnhanceConfig EnhanceConfig{ get; set; }

        /// <summary>
        /// <p>Image erasing configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EraseConfig")]
        public ImageEraseConfig EraseConfig{ get; set; }

        /// <summary>
        /// <p>AI image set configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiPosterSuiteConfig")]
        public AiPosterSuiteConfig AiPosterSuiteConfig{ get; set; }

        /// <summary>
        /// <p>Ai cutout configuration</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiCutoutConfig")]
        public AiCutoutConfig AiCutoutConfig{ get; set; }

        /// <summary>
        /// <p>Ai outpainting configuration</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiExpansionConfig")]
        public AiExpansionConfig AiExpansionConfig{ get; set; }

        /// <summary>
        /// <p>Ai storyboard deconstruction configuration</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiStoryboardConfig")]
        public AiStoryboardConfig AiStoryboardConfig{ get; set; }

        /// <summary>
        /// <p>Image understanding configuration</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnderstandImageConfig")]
        public UnderstandImageConfig UnderstandImageConfig{ get; set; }

        /// <summary>
        /// <p>Image quality assessment configuration</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageQualityConfig")]
        public ImageQualityConfig ImageQualityConfig{ get; set; }

        /// <summary>
        /// <p>Layer fusion configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiComposeConfig")]
        public AiComposeConfig AiComposeConfig{ get; set; }

        /// <summary>
        /// <p>Layer separation configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiDecomposeConfig")]
        public AiDecomposeConfig AiDecomposeConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "EncodeConfig.", this.EncodeConfig);
            this.SetParamObj(map, prefix + "EnhanceConfig.", this.EnhanceConfig);
            this.SetParamObj(map, prefix + "EraseConfig.", this.EraseConfig);
            this.SetParamObj(map, prefix + "AiPosterSuiteConfig.", this.AiPosterSuiteConfig);
            this.SetParamObj(map, prefix + "AiCutoutConfig.", this.AiCutoutConfig);
            this.SetParamObj(map, prefix + "AiExpansionConfig.", this.AiExpansionConfig);
            this.SetParamObj(map, prefix + "AiStoryboardConfig.", this.AiStoryboardConfig);
            this.SetParamObj(map, prefix + "UnderstandImageConfig.", this.UnderstandImageConfig);
            this.SetParamObj(map, prefix + "ImageQualityConfig.", this.ImageQualityConfig);
            this.SetParamObj(map, prefix + "AiComposeConfig.", this.AiComposeConfig);
            this.SetParamObj(map, prefix + "AiDecomposeConfig.", this.AiDecomposeConfig);
        }
    }
}

