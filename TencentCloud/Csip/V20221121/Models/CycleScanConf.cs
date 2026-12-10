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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CycleScanConf : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Period scanning switch. 0: off, 1: on.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public ulong? Enable{ get; set; }

        /// <summary>
        /// <p>Interval type for period scanning. Values:</p><ul><li>DAY: Every several days. For IntervalValueList, take the number of interval days (for example, ["1"] means every day)</li><li>WEEK: Specified weekdays. For IntervalValueList, take 1–7 (Monday–Sunday)</li><li>MONTH: Specified date per month. For IntervalValueList, take 1–31</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntervalType")]
        public string IntervalType{ get; set; }

        /// <summary>
        /// <p>Period value list. The meaning varies with IntervalType:</p><ul><li>IntervalType=DAY: every how many days. For example, ["1"] means every day</li><li>IntervalType=WEEK: day of the week, with values from 1 to 7 (Monday to Sunday)</li><li>IntervalType=MONTH: day of the month, with values from 1 to 31</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntervalValueList")]
        public string[] IntervalValueList{ get; set; }

        /// <summary>
        /// <p>Scan period start time. Format: HH:mm. Example: 02:00.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanStart")]
        public string ScanStart{ get; set; }

        /// <summary>
        /// <p>Scan period end time. Format: HH:mm. For example, 06:00.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanEnd")]
        public string ScanEnd{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "IntervalType", this.IntervalType);
            this.SetParamArraySimple(map, prefix + "IntervalValueList.", this.IntervalValueList);
            this.SetParamSimple(map, prefix + "ScanStart", this.ScanStart);
            this.SetParamSimple(map, prefix + "ScanEnd", this.ScanEnd);
        }
    }
}

