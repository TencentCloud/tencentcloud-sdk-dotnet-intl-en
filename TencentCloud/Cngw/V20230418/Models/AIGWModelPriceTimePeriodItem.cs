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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWModelPriceTimePeriodItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Time period sequence number. Valid values: 1 to 10. Within the same <code>TimePeriods</code> array, the sequence numbers must be consecutive starting from 1.</p><p>Valid values: [1, 10]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodIndex")]
        public ulong? PeriodIndex{ get; set; }

        /// <summary>
        /// <p>Display name of the billing period. Different periods can use the same name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodName")]
        public string PeriodName{ get; set; }

        /// <summary>
        /// <p>Applicable days: <code>Everyday</code> (every day), <code>Weekday</code> (Monday to Friday), or <code>Weekend</code> (Saturday and Sunday). Determined by the request timestamp and the instance time zone.</p><p>Enumeration values:</p><ul><li>Everyday: every day</li><li>Weekday: workdays</li><li>Weekend: weekends</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicableDay")]
        public string ApplicableDay{ get; set; }

        /// <summary>
        /// <p>Start time in the time zone of the gateway instance. Strictly use the <code>HH:MM</code> format. Valid values: <code>00:00</code> to <code>23:59</code>, inclusive.</p><p>Parameter format: HH:MM</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>End time in the time zone of the gateway instance. Strictly use the <code>HH:MM</code> format. Valid values: <code>00:00</code> to <code>23:59</code>, exclusive. <code>00:00</code> to <code>00:00</code> indicates the whole day. Other identical start and end times are invalid. An end time earlier than the start time indicates crossing midnight.</p><p>Parameter format: HH:MM</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>Model input unit price.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputPrice")]
        public string InputPrice{ get; set; }

        /// <summary>
        /// <p>Model output unit price.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputPrice")]
        public string OutputPrice{ get; set; }

        /// <summary>
        /// <p>Cache hit model input unit price.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachedInputPrice")]
        public string CachedInputPrice{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PeriodIndex", this.PeriodIndex);
            this.SetParamSimple(map, prefix + "PeriodName", this.PeriodName);
            this.SetParamSimple(map, prefix + "ApplicableDay", this.ApplicableDay);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "InputPrice", this.InputPrice);
            this.SetParamSimple(map, prefix + "OutputPrice", this.OutputPrice);
            this.SetParamSimple(map, prefix + "CachedInputPrice", this.CachedInputPrice);
        }
    }
}

