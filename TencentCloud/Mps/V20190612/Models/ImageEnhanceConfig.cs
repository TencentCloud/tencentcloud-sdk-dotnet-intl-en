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

    public class ImageEnhanceConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Super-resolution configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuperResolution")]
        public SuperResolutionConfig SuperResolution{ get; set; }

        /// <summary>
        /// Advanced super-resolution configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedSuperResolutionConfig")]
        public AdvancedSuperResolutionConfig AdvancedSuperResolutionConfig{ get; set; }

        /// <summary>
        /// Denoising configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Denoise")]
        public ImageDenoiseConfig Denoise{ get; set; }

        /// <summary>
        /// Comprehensive enhancement configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageQualityEnhance")]
        public ImageQualityEnhanceConfig ImageQualityEnhance{ get; set; }

        /// <summary>
        /// Color enhancement configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColorEnhance")]
        public ColorEnhanceConfig ColorEnhance{ get; set; }

        /// <summary>
        /// Detail enhancement configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharpEnhance")]
        public SharpEnhanceConfig SharpEnhance{ get; set; }

        /// <summary>
        /// Face enhancement configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceEnhance")]
        public FaceEnhanceConfig FaceEnhance{ get; set; }

        /// <summary>
        /// Low-light enhancement configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LowLightEnhance")]
        public LowLightEnhanceConfig LowLightEnhance{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "SuperResolution.", this.SuperResolution);
            this.SetParamObj(map, prefix + "AdvancedSuperResolutionConfig.", this.AdvancedSuperResolutionConfig);
            this.SetParamObj(map, prefix + "Denoise.", this.Denoise);
            this.SetParamObj(map, prefix + "ImageQualityEnhance.", this.ImageQualityEnhance);
            this.SetParamObj(map, prefix + "ColorEnhance.", this.ColorEnhance);
            this.SetParamObj(map, prefix + "SharpEnhance.", this.SharpEnhance);
            this.SetParamObj(map, prefix + "FaceEnhance.", this.FaceEnhance);
            this.SetParamObj(map, prefix + "LowLightEnhance.", this.LowLightEnhance);
        }
    }
}

