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

namespace TencentCloud.Sms.V20190711.Models
{
    using System.Collections.Generic;

    public class CallbackStatusStatistics : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// SMS receipts.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackCount")]
        public ulong? CallbackCount{ get; set; }

        /// <summary>
        /// Successfully submitted SMS messages.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestSuccessCount")]
        public ulong? RequestSuccessCount{ get; set; }

        /// <summary>
        /// Failed SMS receipts.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackFailCount")]
        public ulong? CallbackFailCount{ get; set; }

        /// <summary>
        /// Successful SMS receipts.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackSuccessCount")]
        public ulong? CallbackSuccessCount{ get; set; }

        /// <summary>
        /// Internal carrier errors.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InternalErrorCount")]
        public ulong? InternalErrorCount{ get; set; }

        /// <summary>
        /// Invalid or empty mobile numbers.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvalidNumberCount")]
        public ulong? InvalidNumberCount{ get; set; }

        /// <summary>
        /// Errors such as out-of-service or power-off.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShutdownErrorCount")]
        public ulong? ShutdownErrorCount{ get; set; }

        /// <summary>
        /// Blacklisted mobile numbers.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlackListCount")]
        public ulong? BlackListCount{ get; set; }

        /// <summary>
        /// Carrier frequency limit hits.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrequencyLimitCount")]
        public ulong? FrequencyLimitCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CallbackCount", this.CallbackCount);
            this.SetParamSimple(map, prefix + "RequestSuccessCount", this.RequestSuccessCount);
            this.SetParamSimple(map, prefix + "CallbackFailCount", this.CallbackFailCount);
            this.SetParamSimple(map, prefix + "CallbackSuccessCount", this.CallbackSuccessCount);
            this.SetParamSimple(map, prefix + "InternalErrorCount", this.InternalErrorCount);
            this.SetParamSimple(map, prefix + "InvalidNumberCount", this.InvalidNumberCount);
            this.SetParamSimple(map, prefix + "ShutdownErrorCount", this.ShutdownErrorCount);
            this.SetParamSimple(map, prefix + "BlackListCount", this.BlackListCount);
            this.SetParamSimple(map, prefix + "FrequencyLimitCount", this.FrequencyLimitCount);
        }
    }
}

