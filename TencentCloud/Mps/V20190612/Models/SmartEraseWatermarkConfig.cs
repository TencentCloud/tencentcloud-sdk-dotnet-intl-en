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

    public class SmartEraseWatermarkConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Watermark erasing method.
        /// **Automatic erasing: ** Video watermarks are automatically recognized using an AI model and are erased to generate a new video. It applies to dynamic watermarks.
        /// When automatic erasing is used, if AutoAreas is not specified, the full-screen video image area will be erased automatically. If AutoAreas is specified, the specified area will be erased automatically.
        /// **Specified area erasure:** For static watermarks in fixed positions, we recommend you directly specify the erasure area.
        /// When you choose specified area erasure, import at least one specified region.
        /// 
        /// - auto: automatic erasing.
        /// - custom: specified area erasing.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WatermarkEraseMethod")]
        public string WatermarkEraseMethod{ get; set; }

        /// <summary>
        /// Watermark erasing model.
        /// Basic Edition: provide average effects and high cost performance. It applies to animations or videos with clean backgrounds.
        /// Advanced Edition: provide better effects. It applies to reality-style videos, such as short dramas.
        /// - basic: Basic Edition.
        /// - advanced: Advanced Edition.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WatermarkModel")]
        public string WatermarkModel{ get; set; }

        /// <summary>
        /// Custom area for automatic erasing.
        /// For the specified area, AI models are used to automatically detect and erase the target objects.
        /// Note: When the erasing method is set to custom, this parameter is invalid. When a template is modified, input [] for the erasing area; if this parameter is unspecified, the template area information will remain unchanged.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoAreas")]
        public EraseArea[] AutoAreas{ get; set; }

        /// <summary>
        /// Specify a custom region for erasure.
        /// For the specified area, erase the target objects directly without detection and recognition within a selected time period.
        /// Note: When a template is modified, input [] for the erasing area; if this parameter is unspecified, the template area information will remain unchanged.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomAreas")]
        public EraseTimeArea[] CustomAreas{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WatermarkEraseMethod", this.WatermarkEraseMethod);
            this.SetParamSimple(map, prefix + "WatermarkModel", this.WatermarkModel);
            this.SetParamArrayObj(map, prefix + "AutoAreas.", this.AutoAreas);
            this.SetParamArrayObj(map, prefix + "CustomAreas.", this.CustomAreas);
        }
    }
}

