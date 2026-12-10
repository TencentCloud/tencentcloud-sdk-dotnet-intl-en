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

namespace TencentCloud.Mdl.V20200326.Models
{
    using System.Collections.Generic;

    public class FrameCaptureTemplate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Screenshot template name. Limited to uppercase and lowercase letters and digits. Length [1, 20].
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Screenshot width. Optional. The input range is [0, 3000] and must be a multiple of 2.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public ulong? Width{ get; set; }

        /// <summary>
        /// Screenshot height, optional, input range [0, 3000], must be a multiple of 2
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public ulong? Height{ get; set; }

        /// <summary>
        /// Screenshot interval, an integer between 1 and 3600.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaptureInterval")]
        public ulong? CaptureInterval{ get; set; }

        /// <summary>
        /// Screenshot measurement unit, supports only SECONDS.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaptureIntervalUnits")]
        public string CaptureIntervalUnits{ get; set; }

        /// <summary>
        /// Stretch behavior, supports [DEFAULT|STRETCH_TO_OUTPUT], default is DEFAULT.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScalingBehavior")]
        public string ScalingBehavior{ get; set; }

        /// <summary>
        /// Sharpening degree, an integer between 0 and 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sharpness")]
        public ulong? Sharpness{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "CaptureInterval", this.CaptureInterval);
            this.SetParamSimple(map, prefix + "CaptureIntervalUnits", this.CaptureIntervalUnits);
            this.SetParamSimple(map, prefix + "ScalingBehavior", this.ScalingBehavior);
            this.SetParamSimple(map, prefix + "Sharpness", this.Sharpness);
        }
    }
}

