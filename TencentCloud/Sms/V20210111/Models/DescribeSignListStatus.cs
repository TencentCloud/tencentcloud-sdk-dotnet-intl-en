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

namespace TencentCloud.Sms.V20210111.Models
{
    using System.Collections.Generic;

    public class DescribeSignListStatus : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Signature ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignId")]
        public ulong? SignId{ get; set; }

        /// <summary>
        /// Whether it is Global SMS. 0: Mainland China SMS; 1: Global SMS.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("International")]
        public ulong? International{ get; set; }

        /// <summary>
        /// Signature application status. Valid values: 0: approved; 1: under review.
        /// -1: application rejected or failed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusCode")]
        public long? StatusCode{ get; set; }

        /// <summary>
        /// Review reply, i.e., response given by the reviewer, which is usually the reason for rejection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReviewReply")]
        public string ReviewReply{ get; set; }

        /// <summary>
        /// Signature name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SignName")]
        public string SignName{ get; set; }

        /// <summary>
        /// Application submission time in the format of UNIX timestamp in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// Qualification ID for Mainland China SMS. This field is not currently supported by this API and can be ignored.
        /// Note: Not applicable to Global SMS. The default value is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QualificationId")]
        public ulong? QualificationId{ get; set; }

        /// <summary>
        /// Qualification name for Mainland China SMS. This field is not currently supported by this API and can be ignored.
        /// Note: Not applicable to Global SMS. The default value is an empty string.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QualificationName")]
        public string QualificationName{ get; set; }

        /// <summary>
        /// Qualification status for Mainland China SMS. Valid values:
        /// 0: under review;
        /// 1: approved;
        /// 2: rejected;
        /// 3: pending resubmission after supplementation;
        /// 4: under review after modification;
        /// 5: rejected after modification.
        /// This field is not currently supported by this API and can be ignored.
        /// Note: Not applicable to Global SMS. The default value is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QualificationStatusCode")]
        public long? QualificationStatusCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SignId", this.SignId);
            this.SetParamSimple(map, prefix + "International", this.International);
            this.SetParamSimple(map, prefix + "StatusCode", this.StatusCode);
            this.SetParamSimple(map, prefix + "ReviewReply", this.ReviewReply);
            this.SetParamSimple(map, prefix + "SignName", this.SignName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "QualificationId", this.QualificationId);
            this.SetParamSimple(map, prefix + "QualificationName", this.QualificationName);
            this.SetParamSimple(map, prefix + "QualificationStatusCode", this.QualificationStatusCode);
        }
    }
}

