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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class EnableScheduleOperationDuration : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Date when enabling an asynchronous task is supported
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Periods")]
        public string[] Periods{ get; set; }

        /// <summary>
        /// Enable async start time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeStart")]
        public string TimeStart{ get; set; }

        /// <summary>
        /// Supports enabling asynchronous termination time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeEnd")]
        public string TimeEnd{ get; set; }

        /// <summary>
        /// Enable async time zone
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeZone")]
        public string TimeZone{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Periods.", this.Periods);
            this.SetParamSimple(map, prefix + "TimeStart", this.TimeStart);
            this.SetParamSimple(map, prefix + "TimeEnd", this.TimeEnd);
            this.SetParamSimple(map, prefix + "TimeZone", this.TimeZone);
        }
    }
}

