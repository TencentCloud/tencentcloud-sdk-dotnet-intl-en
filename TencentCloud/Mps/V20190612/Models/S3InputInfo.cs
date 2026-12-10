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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class S3InputInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// S3 bucket.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("S3Bucket")]
        public string S3Bucket{ get; set; }

        /// <summary>
        /// Region of the S3 bucket. Currently supports:  
        /// us-east-1  
        /// eu-west-3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("S3Region")]
        public string S3Region{ get; set; }

        /// <summary>
        /// Media resource path in the S3 bucket.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("S3Object")]
        public string S3Object{ get; set; }

        /// <summary>
        /// AWS private network access key id for media content.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("S3SecretId")]
        public string S3SecretId{ get; set; }

        /// <summary>
        /// key for accessing media content over the AWS private network.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("S3SecretKey")]
        public string S3SecretKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "S3Bucket", this.S3Bucket);
            this.SetParamSimple(map, prefix + "S3Region", this.S3Region);
            this.SetParamSimple(map, prefix + "S3Object", this.S3Object);
            this.SetParamSimple(map, prefix + "S3SecretId", this.S3SecretId);
            this.SetParamSimple(map, prefix + "S3SecretKey", this.S3SecretKey);
        }
    }
}

