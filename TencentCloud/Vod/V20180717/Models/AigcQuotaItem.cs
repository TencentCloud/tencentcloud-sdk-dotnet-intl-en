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

    public class AigcQuotaItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Quota type</p><p>Valid values:</p><ul><li>Image: AIGC image generation task</li><li>Video: AIGC video generation task</li><li>Text: AIGC text generation task</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaType")]
        public string QuotaType{ get; set; }

        /// <summary>
        /// <p>This parameter is valid only when QuotaLimit=Text. It is used to select the ApiToken for quota limiting.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiToken")]
        public string ApiToken{ get; set; }

        /// <summary>
        /// <p>Task quota</p><p>Unit:</p><ul><li>When QuotaLimit=Image, the unit is images</li><li>When QuotaLimit=Video, the unit is seconds</li><li>When QuotaLimit=Text, the unit is tokens</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaLimit")]
        public ulong? QuotaLimit{ get; set; }

        /// <summary>
        /// <p>Used quota</p><p>Unit:</p><ul><li>When QuotaLimit=Image, the unit is images</li><li>When QuotaLimit=Video, the unit is seconds</li><li>When QuotaLimit=Text, the unit is tokens</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Usage")]
        public ulong? Usage{ get; set; }

        /// <summary>
        /// <p>Quota reset cycle.</p><p>Valid values:</p><ul><li>Day: Reset daily.</li><li>Month: Reset on a specified day each month.</li><li>Total: Never reset. The QuotaLimit parameter is the total quota.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaPeriod")]
        public string QuotaPeriod{ get; set; }

        /// <summary>
        /// <p>Reset date of the monthly quota. This parameter is valid only when QuotaPeriod=Month.</p><p>If the selected date does not exist in the current month, the quota is reset at 00:00 on the 1st day of the next month.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResetDay")]
        public ulong? ResetDay{ get; set; }

        /// <summary>
        /// <p>Whether to enable quota setting by model</p><p>Valid values:</p><ul><li>ON: Enable</li><li>OFF: Disable</li></ul><p>Default value: OFF</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelQuotaSwitch")]
        public string ModelQuotaSwitch{ get; set; }

        /// <summary>
        /// <p>Quota set by model. This parameter is valid only when ModelQuotaSwitch=ON.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelQuotas")]
        public AigcModelQuotaWithUsage[] ModelQuotas{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "QuotaType", this.QuotaType);
            this.SetParamSimple(map, prefix + "ApiToken", this.ApiToken);
            this.SetParamSimple(map, prefix + "QuotaLimit", this.QuotaLimit);
            this.SetParamSimple(map, prefix + "Usage", this.Usage);
            this.SetParamSimple(map, prefix + "QuotaPeriod", this.QuotaPeriod);
            this.SetParamSimple(map, prefix + "ResetDay", this.ResetDay);
            this.SetParamSimple(map, prefix + "ModelQuotaSwitch", this.ModelQuotaSwitch);
            this.SetParamArrayObj(map, prefix + "ModelQuotas.", this.ModelQuotas);
        }
    }
}

