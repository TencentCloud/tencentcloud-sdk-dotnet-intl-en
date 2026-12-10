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

namespace TencentCloud.Mdc.V20200828.Models
{
    using System.Collections.Generic;

    public class StreamSelector : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Selection type: PID | TRACK
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectorType")]
        public string SelectorType{ get; set; }

        /// <summary>
        /// Based on the PID configuration selector
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PidSelector")]
        public PidSelector PidSelector{ get; set; }

        /// <summary>
        /// Select a selector based on the Track configuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrackSelector")]
        public TrackSelector TrackSelector{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SelectorType", this.SelectorType);
            this.SetParamObj(map, prefix + "PidSelector.", this.PidSelector);
            this.SetParamObj(map, prefix + "TrackSelector.", this.TrackSelector);
        }
    }
}

