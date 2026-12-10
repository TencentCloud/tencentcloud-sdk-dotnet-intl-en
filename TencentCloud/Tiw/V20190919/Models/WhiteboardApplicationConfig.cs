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

namespace TencentCloud.Tiw.V20190919.Models
{
    using System.Collections.Generic;

    public class WhiteboardApplicationConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task type.
        /// 
        /// recording: Real-time recording.
        /// transcode: Document transcoding.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// Bucket name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketName")]
        public string BucketName{ get; set; }

        /// <summary>
        /// Region of the bucket.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketLocation")]
        public string BucketLocation{ get; set; }

        /// <summary>
        /// Resource prefix of the bucket.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketPrefix")]
        public string BucketPrefix{ get; set; }

        /// <summary>
        /// Destination CDN domain name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultDomain")]
        public string ResultDomain{ get; set; }

        /// <summary>
        /// Callback URL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Callback")]
        public string Callback{ get; set; }

        /// <summary>
        /// Callback authentication key.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackKey")]
        public string CallbackKey{ get; set; }

        /// <summary>
        /// SdkAppId of the whiteboard application.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public long? SdkAppId{ get; set; }

        /// <summary>
        /// IM admin user ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminUserId")]
        public string AdminUserId{ get; set; }

        /// <summary>
        /// IM admin user signature.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminUserSig")]
        public string AdminUserSig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "BucketName", this.BucketName);
            this.SetParamSimple(map, prefix + "BucketLocation", this.BucketLocation);
            this.SetParamSimple(map, prefix + "BucketPrefix", this.BucketPrefix);
            this.SetParamSimple(map, prefix + "ResultDomain", this.ResultDomain);
            this.SetParamSimple(map, prefix + "Callback", this.Callback);
            this.SetParamSimple(map, prefix + "CallbackKey", this.CallbackKey);
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "AdminUserId", this.AdminUserId);
            this.SetParamSimple(map, prefix + "AdminUserSig", this.AdminUserSig);
        }
    }
}

