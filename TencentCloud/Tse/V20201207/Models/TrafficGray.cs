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

namespace TencentCloud.Tse.V20201207.Models
{
    using System.Collections.Generic;

    public class TrafficGray : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Grayscale release rules for traffic, grayscale by ratio or preheat method
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// Grayscale percentage value 1-100 by proportion
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Percent")]
        public long? Percent{ get; set; }

        /// <summary>
        /// Preheated interval
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntervalSecond")]
        public long? IntervalSecond{ get; set; }

        /// <summary>
        /// Preheated curvature
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Curvature")]
        public long? Curvature{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "Percent", this.Percent);
            this.SetParamSimple(map, prefix + "IntervalSecond", this.IntervalSecond);
            this.SetParamSimple(map, prefix + "Curvature", this.Curvature);
        }
    }
}

