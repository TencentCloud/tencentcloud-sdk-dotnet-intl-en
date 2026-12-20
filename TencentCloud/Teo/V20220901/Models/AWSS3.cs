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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class AWSS3 : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Service endpoint domain name corresponding to the AWS S3 bucket. For valid values, see <a href="https://docs.aws.amazon.com/zh_cn/general/latest/gr/rande.html#regional-endpoints">AWS service endpoints</a>. For example: s3.us-west-2.amazonaws.com.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Endpoint")]
        public string Endpoint{ get; set; }

        /// <summary>
        /// <p>Name of the AWS S3 bucket. You can view the bucket name in the Buckets list in the AWS S3 console.<br>The name must be 3–63 characters in length, and can contain only lowercase letters, digits, periods (.), and hyphens (-). It must start and end with a letter or digit.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketName")]
        public string BucketName{ get; set; }

        /// <summary>
        /// <p>Directory path in the AWS S3 bucket where log files are stored. Use <code>/</code> as the separator to create multi-level directories. Relative path segments such as <code>./..</code> are not allowed. The total path length cannot exceed 1024 bytes.<br>If the directory path exists, it will be used directly. If it does not exist, it will be created automatically.<br>Directory names can contain only letters, digits, and <code>!-_.*&#39;()</code>.<br>Example: <code>eo-logs/l7-access-logs</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>ARN of the IAM role that authorizes EdgeOne to access the AWS S3 bucket.<br>You need to first create an IAM role in your AWS account that grants EdgeOne write permissions (for creation details, see <a href="https://www.tencentcloud.com/document/product/1552/96007?from_cn_redirect=1">Shipping to AWS S3</a>). After creation, you can view and copy the ARN of the role at the top of the role details page in the AWS IAM console.<br>Example: <code>arn:aws:iam::123456789012:role/eo-logs</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleARN")]
        public string RoleARN{ get; set; }

        /// <summary>
        /// <p>Data compression type. Valid values: <ul><li> gzip: gzip compression.</li></ul>If this parameter is not specified, compression is not enabled.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompressType")]
        public string CompressType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Endpoint", this.Endpoint);
            this.SetParamSimple(map, prefix + "BucketName", this.BucketName);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "RoleARN", this.RoleARN);
            this.SetParamSimple(map, prefix + "CompressType", this.CompressType);
        }
    }
}

